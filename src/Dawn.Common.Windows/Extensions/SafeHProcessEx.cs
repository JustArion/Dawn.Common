namespace Dawn.Common.Windows.Extensions;

public static class SafeHProcessEx
{
    extension(SafeHPROCESS proc)
    {
        public NtQueryResult<T> QueryInformation<T>(PROCESSINFOCLASS processInfo) where T : struct => NtQueryInformationProcess<T>(proc, processInfo);

        public bool Is32BitProcess
        {
            get
            {
                IsWow64Process(proc, out var wow64);
                return wow64;
            }
        }

        public int ParentId
        {
            get
            {
                if (!proc.Is32BitProcess) 
                    return (int)proc.ProcessBasicInformation.Unwrap().InheritedFromUniqueProcessId;
                
                var pid = proc.GetId();
                    
                var snap = CreateToolhelp32Snapshot(TH32CS.TH32CS_SNAPPROCESS);
                return (from entry in snap.EnumProcess32() 
                        where entry.th32ProcessID == pid 
                        select (int)entry.th32ParentProcessID)
                    .FirstOrDefault();
            }
        }
        
        public Result<PROCESS_BASIC_INFORMATION> ProcessBasicInformation
        {
            get
            {
                if (proc.Is32BitProcess && Environment.Is64BitProcess)
                    return new PlatformNotSupportedException("Unable to query a 32-bit process from a 64-bit process.");
                
                return proc.QueryInformation<PROCESS_BASIC_INFORMATION>(PROCESSINFOCLASS.ProcessBasicInformation)
                    .GetValueOrDefault();
            }
        }
    }
}