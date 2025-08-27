using Platform.Api.Configuration;
using Platform.Api.Infrastructure.Data;

namespace Platform.Api.Infrastructure.Extensions;

public static class HostExtensions
{
    public static async Task InitializeDatabaseAsync(this IHost host, AppConfigurationSettings appConfiguration)
    {
        using var scope = host.Services.CreateScope();
        var initializer = scope.ServiceProvider.GetRequiredService<AppDbContextInitializer>();
        await initializer.InitialiseAsync();

        var env = host.Services.GetRequiredService<IHostEnvironment>();
        if (env.IsDevelopment() && appConfiguration.SeedData)
            await initializer.SeedAsync();
    }
}