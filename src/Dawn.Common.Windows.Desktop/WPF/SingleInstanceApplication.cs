using System.Text;
using JetBrains.Annotations;
using WPFApplication = System.Windows.Application;

namespace Dawn.Common.Windows.Desktop.WPF;

[PublicAPI]
public class SingleInstanceApplication : WPFApplication
{
    private static void AttachToParent() => AttachConsole(ATTACH_PARENT_PROCESS);

    protected SingleInstanceApplication()
    {
        AttachToParent();
        Console.WriteLine();
        
        #if RELEASE
        var name = Application.ProductName!;
        name = Convert.ToBase64String(Encoding.UTF8.GetBytes(name));
        
        var mutex = new Mutex(true, name, out var createdNew);
        
        if (createdNew)
        {
            GC.KeepAlive(mutex);
            
            AppDomain.CurrentDomain.ProcessExit += (_, _) => mutex.Dispose();
            return;
        }
        mutex.Dispose();
        
        Console.Error.WriteLine("Another instance of this application is already running.");

        Shutdown(1);
        #endif
    }
    
    [Conditional("RELEASE")]
    public static void Ensure()
    {
        var name = Application.ProductName!;
        name = Convert.ToBase64String(Encoding.UTF8.GetBytes(name));

        var mutex = new Mutex(true, name, out var createdNew);

        AppDomain.CurrentDomain.ProcessExit += (_, _) =>
        {
            mutex.Dispose();
            Log.CloseAndFlush();
        };

        if (createdNew)
        {
            GC.KeepAlive(mutex);
            Log.Verbose("Mutex registered as {ProductName} [{Base64ProductName}]", Application.ProductName!, name);
            return;
        }

        CloseImposterProcess();
    }

    /// <summary>
    /// If the previous instance is open but non-responsive. We kill it, otherwise we terminate our current process
    /// </summary>
    private static void CloseImposterProcess()
    {
        var currentProcess = Process.GetCurrentProcess();

        var otherProcess = Process.GetProcessesByName(currentProcess.ProcessName).FirstOrDefault(p => p.Id != currentProcess.Id);

        if (otherProcess == null)
            return;

        if (!otherProcess.Responding && otherProcess.StartTime < currentProcess.StartTime)
        {
            try
            {
                Log.Debug("Duplicate process is not responding and has a singleton lock. Killing duplicate process[{DuplicateId}]", otherProcess.Id);
                otherProcess.Kill();
            }
            catch (Exception e)
            {
                Log.Error(e, "Failed to kill other process: {Pid}", otherProcess.Id);
            }

            return;
        }

        Log.Warning("Another instance of the application is already running '{ProcessName}' ({OtherProcessId})", otherProcess.ProcessName + ".exe", otherProcess.Id);
        Environment.Exit(1);
    }
}

