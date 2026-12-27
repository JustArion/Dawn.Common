using System.Text;
using Dawn.Common.Models;
using JetBrains.Annotations;

namespace Dawn.Common.Windows.Extensions;

[PublicAPI]
public static class ProcessEx
{
    internal readonly record struct WeakId(int PID, DateTime StartTime)
    {
        public static implicit operator WeakId(Process proc) => new(proc.Id, Static.SuppressExceptions(() => proc.StartTime));

        public static bool operator ==(WeakId? a, WeakId? b) => a?.PID == b?.PID && a?.StartTime == b?.StartTime;
        public static bool operator !=(WeakId? a, WeakId? b) => !(a == b);
    }

    internal static readonly BoundedCache<WeakId, int> _parentProcessIdCache = new(EVICTION_LIMIT);
    internal static readonly BoundedCache<WeakId, FileInfo> _processFilePathCache = new(EVICTION_LIMIT);
    internal const int EVICTION_LIMIT = 100;
    internal static int GetParentProcessId(Process proc)
    {
        var safeProc = new SafeHPROCESS(proc.Handle, false);

        return safeProc.ParentId;
    }

    internal static Result<string> GetProcessFilePath(Process proc)
    {
        var sb = new StringBuilder(MAX_PATH);
        var length = (uint)sb.Capacity + 1;
        return QueryFullProcessImageName(proc.Handle, PROCESS_NAME.PROCESS_NAME_WIN32, sb, ref length) 
            ? sb.ToString() 
            : Result.FromLastError();
    }
    
    private static bool IsSystemProcess(Process proc) => proc.Id <= SYSTEM_ID || Static.SuppressExceptions(()=> proc.StartTime) == default;

    private const int SYSTEM_ID = 4;
    private const int IDLE_ID = 0;
    extension(Process proc)
    {
        public Result<int> ParentId
        {
            get
            {
                try
                {
                    if (IsSystemProcess(proc))
                        return SYSTEM_ID;
                
                    return _parentProcessIdCache.TryGetValue(proc, out var parent) 
                        ? parent 
                        : _parentProcessIdCache.GetOrAdd(proc, _ => GetParentProcessId(proc));
                }
                catch (Exception e)
                {
                    return e;
                }
            }
        }

        public Result<Process> GetParentProcess()
        {
            try
            {
                return Process.GetProcessById(proc.ParentId);
            }
            catch (Exception e)
            {
                return e;
            }
        }
        
        public Result<string> GetCommandLine()
        {
            // We're using OpenProcess here since proc.Handle can throw an Access Exception when the target process is elevated, this call won't throw that and we can get the CL Info
            using var hProc = OpenProcess(ACCESS_MASK.FromEnum(ProcessAccess.PROCESS_QUERY_LIMITED_INFORMATION), false, (uint)proc.Id);
            if (hProc.IsInvalid)
                return Result.FromLastError();
            
            var rCommandLine = NtQueryInformationProcess<UNICODE_STRING>(hProc, PROCESSINFOCLASS.ProcessCommandLineInformation);
            if (rCommandLine.IsInvalid)
                return Result.FromLastError();

            return rCommandLine.Value.ToString();
        }

        public Result<FileInfo> FilePath
        {
            get
            {
                try
                {
                    if (proc.Id == 0)
                        return new Error($"Process {proc.Id} ({proc.ProcessName}) has no file path");

                    if (_processFilePathCache.TryGetValue(proc, out var filePath))
                        return filePath;

                    var result = GetProcessFilePath(proc);
                    if (result is Error error)
                        return error;

                    return _processFilePathCache.GetOrAdd(proc, _ => new FileInfo(result.Unwrap()));
                }
                catch (Exception e)
                {
                    return e;
                }
            }
        }
    }
}