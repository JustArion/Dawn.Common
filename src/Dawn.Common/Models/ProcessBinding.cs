using JetBrains.Annotations;

namespace Dawn.Common.Models;

[PublicAPI]
public sealed class ProcessBinding : IDisposable
{
    private readonly Action<int> _onExit;
    private readonly Process? _boundProcess;
    private CancellationTokenSource? _exitWaitCts;
    private readonly string? _processName;
    private int? _exitCode;
    
    public static ProcessBinding BindTo(int processId, Action<int> onExit) => new(processId, onExit);
    public static ProcessBinding BindTo(int processId) => new(processId);
    public ProcessBinding(int pid, Action<int> onExit)
    {
        _onExit = onExit;
        try
        {
            _boundProcess = Process.GetProcessById(pid);
            _processName = _boundProcess.ProcessName;

            SubscribeOrWaitForExit(_boundProcess);

            // Log.Debug("Bound to process ({Pid})", pid);
        }
        catch (Exception e)
        {
            Log.Warning(e, "Failed to bind to process ({Pid})", pid);
            OnProcessExit(this, EventArgs.Empty);
        }
    }

    public ProcessBinding(int pid) : this(pid, Environment.Exit) {}

    private void SubscribeOrWaitForExit(Process proc)
    {
        try
        {
            proc.EnableRaisingEvents = true;
            proc.Exited += OnProcessExit;
        }
        catch (Exception)
        {
            Log.Verbose("Unable to get notified when '{ProceName}' ({Pid}) exits. Spawning wait task instead", _processName, proc.Id);

            _exitWaitCts = new();
            Task.Factory.StartNew(WaitForProcessExitAsync, TaskCreationOptions.LongRunning);
        }
    }

    private Task WaitForProcessExitAsync()
    {
        try
        {
            try
            {
                if (_boundProcess!.TryWaitForExitStatus(Timeout.InfiniteTimeSpan, out var status)) 
                    _exitCode = status.ExitCode;
            
                OnProcessExit(this, EventArgs.Empty);
            }
            catch (Exception e)
            {
                Log.Error(e, "Exception during wait for process exit for process {Name}", _processName);
            }

            return Task.CompletedTask;
        }
        catch (Exception exception)
        {
            return Task.FromException(exception);
        }
    }

    private void OnProcessExit(object? sender, EventArgs e)
    {
        int exitCode;
        try
        {
            exitCode = _exitCode ?? _boundProcess!.ExitCode;
            Log.Verbose("Bound process '{ProcessName}' has exited (Exit Code: {ExitCode})", _processName, exitCode);
        }
        catch (Exception ex)
        {
            exitCode = ex.HResult;
            Log.Error(ex, "Exception when getting the exit code for {ProcessName}", _processName);
        }

        _onExit(exitCode);
    }

    private bool _disposed;
    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        GC.SuppressFinalize(this);
        _exitWaitCts?.Cancel();
        _boundProcess?.Dispose();
    }
}
