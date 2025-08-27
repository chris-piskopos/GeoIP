using Hangfire.Console;
using Serilog.Core;
using Serilog.Events;

namespace Platform.Api.Infrastructure.Logging;

public class HangfireContextSink(IFormatProvider formatProvider) : ILogEventSink
{
    public const string PerformContextProperty = "PerformContext";

    private readonly IFormatProvider formatProvider = formatProvider;

    public void Emit(LogEvent logEvent)
    {
        var message = logEvent.RenderMessage(formatProvider);

        if (logEvent.Properties.TryGetValue(PerformContextProperty, out var propertyValue))
        {
            var context = (propertyValue as PerformContextProperty)?.PerformContext;
            context?.WriteLine(ConsoleTextColor.Green, DateTimeOffset.Now + " " + message);
        }
    }
}
