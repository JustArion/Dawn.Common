using Dawn.Common.Serilog.Enrichers;
using Serilog.Configuration;
using Serilog.Core;

namespace Dawn.Common.Extensions;

public static class LoggerEnrichmentConfigurationEx
{
    extension(LoggerEnrichmentConfiguration config)
    {
        public LoggerConfiguration WithClassName() => config.With<ClassNameEnricher>();
        public LoggerConfiguration WithArguments() => config.With<LaunchArgumentEnricher>();
    }
}