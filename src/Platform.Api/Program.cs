using Platform.Api;
using Platform.Api.Configuration;
using Platform.Api.Infrastructure.Extensions;
using Platform.Shared.Extensions;
using Serilog;
using Config = Platform.Shared.Extensions.ConfigurationExtensions;
using Env = Platform.Shared.Constants.EnvironmentNames;
using Logging = Platform.Shared.Extensions.LoggingExtensions;

var configuration = Config.CreateDefaultConfigurationBuilder(Env.ASPNETCORE_ENVIRONMENT).Build();
Log.Logger = Logging.CreateBootstrapSerilogLogger(configuration);
Log.Information("Starting up");

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Add Logging (Serilog)
    builder.Host.UseSerilogLogger();

    // Serilog Debugging
    //Serilog.Debugging.SelfLog.Enable(Console.Error);

    // Add Services
    builder.Services
        .AddApiServer(builder.Configuration)
        .AddHangFireServer(builder.Configuration)
        .ConfigureSettings(builder.Configuration)
        .AddDatabase(builder.Configuration)
        .AddServices(builder.Configuration);

    var app = builder.Build();

    // Configure Services
    app.ConfigureApiServer(builder.Configuration)
        .ConfigureHangfireDashboard();

    // App Configuration Settings
    var appConfiguration = app.Configuration.GetSectionOf<AppConfigurationSettings>();

    // Initialize Database
    if (appConfiguration.InitializeData)
        await app.InitializeDatabaseAsync(appConfiguration);

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Unhandled exception");
}
finally
{
    Log.Information("Shutdown completed");
    Log.CloseAndFlush();
}
