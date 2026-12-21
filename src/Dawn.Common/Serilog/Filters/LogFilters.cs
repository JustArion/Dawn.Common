using Serilog.Core;

namespace Dawn.Common.Serilog.Filters;

internal static class LogFilters
{
    public static ILogEventFilter DeduplicationFilter(TimeSpan ts) => new DeduplicationFilter(ts);
}
