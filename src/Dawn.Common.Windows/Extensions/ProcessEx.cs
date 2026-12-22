using System.Collections.Concurrent;
using System.Management;
using System.Text;

namespace Dawn.Common.Windows.Extensions;

public static class ProcessEx
{
    internal readonly record struct WeakId(int PID, DateTime StartTime)
    {
        public static implicit operator WeakId(Process proc) => new(proc.Id, Static.SuppressExceptions(() => proc.StartTime));

        public static bool operator ==(WeakId? a, WeakId? b) => a?.PID == b?.PID && a?.StartTime == b?.StartTime;
        public static bool operator !=(WeakId? a, WeakId? b) => !(a == b);
    }
    
    internal static readonly ConcurrentDictionary<WeakId, int> _parentProcessIdCache = [];
    internal static readonly ConcurrentDictionary<WeakId, FileInfo> _processFilePathCache = [];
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
                
                    if (_parentProcessIdCache.TryGetValue(proc, out var parent))
                        return parent;

                    parent = GetParentProcessId(proc);
                    // Extended system processes will error since they also don't have start times, throwing an exception
                    // So they will never get cached
                    if (!_parentProcessIdCache.TryAdd(proc, parent) || _parentProcessIdCache.Count <= EVICTION_LIMIT) 
                        return parent;

                    // The oldest entry is removed. [2] -> [1] -> [0]
                    var oldest = _parentProcessIdCache.First();
                    _parentProcessIdCache.TryRemove(oldest);

                    return parent;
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

                    var fi = new FileInfo(result.Unwrap());

                    if (!_processFilePathCache.TryAdd(proc, fi) || _processFilePathCache.Count <= EVICTION_LIMIT)
                        return fi;

                    // The oldest entry is removed. [2] -> [1] -> [0]
                    var oldest = _processFilePathCache.First();
                    _processFilePathCache.TryRemove(oldest);

                    return fi;
                }
                catch (Exception e)
                {
                    return e;
                }
            }
        }
    }
}