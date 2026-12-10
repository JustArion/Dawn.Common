using Dawn.Common.Models;
using Serilog.Core;
using Serilog.Events;

namespace Dawn.Common.Serilog.Enrichers;

public class LaunchArgumentEnricher : ILogEventEnricher
{
    private static readonly StandardLaunchArgs _args = new(Environment.GetCommandLineArgs(), false);
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("ProcessArguments", _args.RawArgs.Skip(1)));
    }
}