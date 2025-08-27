using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Platform.Shared.Configuration;

namespace Platform.Shared.Extensions;

public static class CoreExtensions
{
    /// <summary>
    /// Add CORS. This defines a CORS policy called "default" (Note: this is for javascript client).
    /// </summary>
    /// <param name="services">Service Collection</param>
    /// <returns>Service Collection</returns>
    public static IServiceCollection AddCORS(this IServiceCollection services)
    {
        var serviceProvider = services.BuildServiceProvider();
        var configuration = serviceProvider.GetService<IConfiguration>();
        var cors = configuration?.GetSectionOf<CORS>();

        if (cors!.AllowAnyOrigin)
        {
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(builder =>
                {
                    builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
                });
            });
        }
        else
        {
            var allowedOrigins = cors?.AllowedOrigins?.ToArray();
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(builder =>
                {
                    builder.WithOrigins(allowedOrigins!)
                    .SetIsOriginAllowedToAllowWildcardSubdomains()
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
                });
            });
        }

        return services;
    }

    /// <summary>
    /// Add Default Services
    /// </summary>
    /// <param name="mvcBuilder">IMvcBuilder</param>
    /// <returns>IMvcBuilder</returns>
    public static IMvcBuilder AddDefaultServices(this IMvcBuilder mvcBuilder)
    {
        mvcBuilder.Services.AddDefaultServices();
        return mvcBuilder;
    }

    /// <summary>
    /// Add Default Services
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddDefaultServices(this IServiceCollection services)
    {
        services.AddOptions();
        services.AddHttpContextAccessor();
        return services;
    }

    /// <summary>
    /// Use Error Handling
    /// </summary>
    /// <param name="app">IApplicationBuilder</param>
    /// <returns>IApplicationBuilder</returns>
    public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder app)
    {
        return app.UseExceptionHandler("/error");
    }

    /// <summary>
    /// Use CORS. This defines a CORS policy called "default" (Note: this is for javascript client).
    /// </summary>
    /// <param name="app">IApplicationBuilder</param>
    /// <returns>IApplicationBuilder</returns>
    public static IApplicationBuilder UseCORS(this IApplicationBuilder app)
    {
        return app.UseCors();
    }

    /// <summary>
    /// Use Application Lifetime.
    /// </summary>
    /// <param name="app">IApplicationBuilder</param>
    /// <returns>IApplicationBuilder</returns>
    public static IApplicationBuilder UseApplicationLifetime(this WebApplication app)
    {
        ILogger logger = app.Logger;
        IHostApplicationLifetime lifetime = app.Lifetime;
        IWebHostEnvironment env = app.Environment;

        var applicationName = env.ApplicationName;

        // Register application events
        lifetime.ApplicationStarted.Register(() => { logger.LogInformation("{AppName} started.", applicationName); });
        lifetime.ApplicationStopping.Register(() => { logger.LogWarning("{AppName} stopping.", applicationName); });
        lifetime.ApplicationStopped.Register(() => { logger.LogWarning("{AppName} stopped.", applicationName); });

        return app;
    }

}
