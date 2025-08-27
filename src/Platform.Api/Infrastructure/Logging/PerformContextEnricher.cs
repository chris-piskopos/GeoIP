using Hangfire.Server;
using Serilog.Core;
using Serilog.Events;

namespace Platform.Api.Infrastructure.Logging;

public class PerformContextEnricher(PerformContext performContext) : ILogEventEnricher
{
    private readonly PerformContext performContext = performContext;

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        logEvent.AddPropertyIfAbsent(new LogEventProperty(HangfireContextSink.PerformContextProperty, new PerformContextProperty(performContext)));
    }
}
