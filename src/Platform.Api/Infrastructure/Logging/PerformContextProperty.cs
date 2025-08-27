using Hangfire.Server;
using Serilog.Events;

namespace Platform.Api.Infrastructure.Logging;

public class PerformContextProperty(PerformContext performContext) : LogEventPropertyValue
{
    public PerformContext PerformContext { get; } = performContext;

    public override void Render(TextWriter output, string? format = null, IFormatProvider? formatProvider = null)
    {

    }
}
