namespace Dawn.Common.Serilog.Enrichers;

using System.Diagnostics;
using System.Text.RegularExpressions;
using global::Serilog.Core;
using global::Serilog.Events;

public class ClassNameEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var frames = new StackTrace().GetFrames();

        foreach (var frame in frames)
        {
            var typeName = DiagnosticMethodInfo.Create(frame)?.DeclaringTypeName;

            // DiagnosticMethodInfo.Create can return null in trimmed configurations.
            if (string.IsNullOrEmpty(typeName) ||
                typeName == typeof(ClassNameEnricher).FullName ||
                typeName.StartsWith("Serilog.", StringComparison.Ordinal))
            {
                continue;
            }

            logEvent.AddPropertyIfAbsent(
                propertyFactory.CreateProperty("Source", GetClassName(typeName)));
            return;
        }
    }

    
    private static string? GetClassName(string type)
    {
        var last = type.Split('.').LastOrDefault();

        var str = last?.Split('+').FirstOrDefault()?.Replace("`1", string.Empty).Replace('_', '-');

        return str;
    }
}