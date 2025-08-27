using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Serilog.Extensions.Hosting;

namespace Platform.Shared.Extensions;

/// <summary>
/// Logging Extensions
/// </summary>
public static class LoggingExtensions
{
    /// <summary>
    /// Create Bootstrap Serilog Logger
    /// </summary>
    /// <param name="configuration">IConfiguration</param>
    /// <returns>ReloadableLogger</returns>
    public static ReloadableLogger CreateBootstrapSerilogLogger(IConfiguration configuration)
    {
        var logger = new LoggerConfiguration()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            //.WriteTo.Console()
            .CreateBootstrapLogger();
        return logger;
    }

    /// <summary>
    /// Create Serilog Logger
    /// </summary>
    /// <param name="configuration">IConfiguration</param>
    /// <returns>Logger</returns>
    public static Serilog.Core.Logger CreateSerilogLogger(IConfiguration configuration)
    {
        var logger = new LoggerConfiguration()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            //.WriteTo.Console()
            .CreateLogger();
        return logger;
    }

    /// <summary>
    /// Use Serilog Logger
    /// </summary>
    /// <param name="builder">IHostBuilder</param>
    /// <returns>IHostBuilder</returns>
    public static IHostBuilder UseSerilogLogger(this IHostBuilder builder)
    {
        builder.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        //.WriteTo.Console()
        .Enrich.WithProperty("Application", context.HostingEnvironment.ApplicationName)
        .Enrich.WithProperty("Environment", context.HostingEnvironment.EnvironmentName));
        return builder;
    }
}
