using System.Reactive.Disposables;
using Humanizer;
using MethodBoundaryAspect.Fody.Attributes;

namespace Dawn.Common;

[Serializable]
public class PerformanceMonitor(int warnDurationMs = -1, bool differentiateBetweenWarmups = false) : OnMethodBoundaryAspect
{
    private static readonly HashSet<string> _warmedUpMembers = [];
    public override void OnEntry(MethodExecutionArgs args)
    {
        args.MethodExecutionTag = Stopwatch.GetTimestamp();
    }

    public override void OnExit(MethodExecutionArgs args)
    {
        var ts = (long)args.MethodExecutionTag;
        var sw = Stopwatch.GetElapsedTime(ts);
        var method = args.Method;

        if ((int)sw.TotalMilliseconds == 0)
            return;

        var shouldWarn = warnDurationMs > 0 && sw.TotalMilliseconds > warnDurationMs;
        var type = method.DeclaringType?.Name;
        var methodName = method.Name;

        if (differentiateBetweenWarmups && !_warmedUpMembers.Add(type + methodName))
        {
            if (shouldWarn)
                Log.Warning("Warm-Up for {Type}::{MethodName} took {Time:F0} which is higher than the expected {Expected}ms", type, methodName, Math.Round(sw.TotalMilliseconds), warnDurationMs);
            else Log.Verbose("Warm-Up for {Type}::{MethodName} took {Time:F0}ms", type, methodName, Math.Round(sw.TotalMilliseconds));
        }
        else
        {
            if (shouldWarn)
                Log.Warning("{Type}::{MethodName} took {Time:F0} which is higher than the expected {Expected}ms", type, methodName, Math.Round(sw.TotalMilliseconds), warnDurationMs);
            else Log.Verbose("{Type}::{MethodName} took {Time:F0}ms", type, methodName, Math.Round(sw.TotalMilliseconds));
        }


    }
    
    public static IDisposable Monitor(Action<TimeSpan> callback)
    {
        var sw = Stopwatch.GetTimestamp();

        return Disposable.Create(() => callback(Stopwatch.GetElapsedTime(sw)));
    }
}