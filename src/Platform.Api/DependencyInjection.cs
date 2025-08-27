using Hangfire;
using Hangfire.Console;
using Hangfire.Heartbeat;
using Hangfire.Heartbeat.Server;
using Hangfire.InMemory;
using Hangfire.PostgreSql;
using Hangfire.PostgreSql.Factories;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Platform.Api.Configuration;
using Platform.Api.Infrastructure.Authorization;
using Platform.Api.Infrastructure.Data;
using Platform.Api.Services;
using Platform.Shared.Extensions;
using Scalar.AspNetCore;
using Serilog;
using System.Reflection;
using System.Text.Json.Serialization;

namespace Platform.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApiServer(this IServiceCollection services, IConfiguration configuration)
    {
        // Add services to the container.

        // Add CORS
        services.AddCORS();

        // Add Response Compression
        services.AddResponseCompression();

        // Add Controllers & Common Services
        services.AddControllers()
            .AddNewtonsoftJson(x => x.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore)
            .AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles)
            .AddDefaultServices();

        var appConfiguration = configuration.GetSectionOf<AppConfigurationSettings>();

        var assemblyInfo = Assembly.GetExecutingAssembly().GetAssemblyInfo();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        services.AddOpenApi("v1", options =>
        {
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Info.Title = appConfiguration.Name; // assemblyInfo.Product;
                document.Info.Description = assemblyInfo.Description;
                document.Info.Version = assemblyInfo.Version;
                //document.Info.Contact = new OpenApiContact { Name = "Test", Email = "test@test.com" };
                return Task.CompletedTask;
            });
        });

        return services;
    }

    public static WebApplication ConfigureApiServer(this WebApplication app, IConfiguration configuration)
    {
        // Applies forwarded headers
        app.UseForwardedHeaders(new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
        });

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
        {
            app.MapScalarApiReference(); // scalar/v1
            app.MapOpenApi(); // openapi/v1.json
        }

        app.UseHttpsRedirection();

        // Use Serilog Request Logging
        app.UseSerilogRequestLogging();

        // Use Error Handling Middleware
        app.UseErrorHandling();

        app.UseCORS();
        app.UseResponseCompression();
        app.UseApplicationLifetime();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        return app;
    }

    public static IServiceCollection AddHangFireServer(this IServiceCollection services, IConfiguration configuration, string connection = "HangfireConnection")
    {
        // Get Settings
        var settings = configuration.GetSectionOf<HangfireSettings>();

        // Get DB Connection String
        var connectionString = settings.Storage == StorageName.SqlServer
            ? GetHangfireSqlServerConnectionString(configuration, connection)
            : configuration.GetConnectionString(connection);

        // Add Hangfire services.
        services.AddHangfire(options =>
        {
            options.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
           .UseSimpleAssemblyNameTypeSerializer()
           .UseRecommendedSerializerSettings()
           .UseFilter(new AutomaticRetryAttribute { Attempts = settings.JobRetryAttempts })
           .UseHeartbeatPage(checkInterval: TimeSpan.FromSeconds(1))
           .UseConsole();

            switch (settings.Storage)
            {
                case StorageName.Memory: options.UseInMemoryStorage(); break;
                case StorageName.SqlServer: options.UseSqlServerStorage(connectionString); break;
                case StorageName.Postgres: options.UsePostgreSqlStorage(c => c.UseNpgsqlConnection(connectionString)); break;
                default: options.UseInMemoryStorage(); break;
            }
        });

        JobStorage myJobStorage = settings.Storage switch
        {
            StorageName.Memory => new InMemoryStorage(),
            StorageName.SqlServer => new SqlServerStorage(connectionString),
            StorageName.Postgres => new PostgreSqlStorage(new NpgsqlConnectionFactory(connectionString, new PostgreSqlStorageOptions())),
            _ => new InMemoryStorage(),
        };

        var additionalProcesses = new[] { new ProcessMonitor(checkInterval: TimeSpan.FromSeconds(1)) };

        // Add the processing server as IHostedService
        services.AddHangfireServer((_, options) =>
        {
            //options.WorkerCount = 1;
        }, myJobStorage, additionalProcesses);

        return services;
    }

    public static WebApplication ConfigureHangfireDashboard(this WebApplication app)
    {
        // Get Settings
        var settings = app.Configuration.GetSectionOf<HangfireSettings>();

        // Add Basic Authorization
        var basicAuthorization = settings.DashboardAuthorization.AddBasicAuthorization();

        // Hangfire Dashboard (Monitoring UI allows you to see and control any aspect of background job processing)
        app.UseHangfireDashboard(settings.DashboardPath, new DashboardOptions
        {
            AppPath = null,
            DashboardTitle = settings.DashboardTitle,
            DefaultRecordsPerPage = 20,
            Authorization = basicAuthorization is not null ? [basicAuthorization] : [],
        });

        return app;
    }

    public static IServiceCollection ConfigureSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ApiSettings>(configuration.GetSection(nameof(ApiSettings)))
            .AddSingleton(s => s.GetRequiredService<IOptions<ApiSettings>>().Value);

        return services;
    }

    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSqlServerDatabase<AppDbContext>(configuration, "DefaultConnection");
        services.AddScoped<AppDbContextInitializer>();
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        var apiSettings = configuration.GetSectionOf<ApiSettings>();

        // Add Services  
        services.AddHttpClient<IGeoIpService, GeoIpService>(c =>
        {
            c.BaseAddress = new Uri(apiSettings.BaseAddress);
        });

        return services;
    }

    private static string GetHangfireSqlServerConnectionString(IConfiguration configuration, string connectionName)
    {
        var connectionString = configuration.GetConnectionString(connectionName);

        var builder = new SqlConnectionStringBuilder(connectionString);
        var dbName = builder.InitialCatalog;

        var masterConnectionString = connectionString!.Replace($"Database={dbName}", "Database=master");

        using (var connection = new SqlConnection(masterConnectionString))
        {
            connection.Open();
            using var command = new SqlCommand(string.Format(
                @"IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'{0}') 
                                    create database [{0}];
                      ", dbName), connection);
            command.ExecuteNonQuery();
        }

        return connectionString!;
    }
}
