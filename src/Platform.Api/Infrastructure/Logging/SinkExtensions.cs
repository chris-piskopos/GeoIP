using Serilog;
using Serilog.Configuration;

namespace Platform.Api.Infrastructure.Logging;

public static class SinkExtensions
{
    public static LoggerConfiguration HangfireContextSink(this LoggerSinkConfiguration loggerSinkConfiguration, IFormatProvider? formatProvider = null)
    {
        return loggerSinkConfiguration.Sink(new HangfireContextSink(formatProvider!));
    }
}
