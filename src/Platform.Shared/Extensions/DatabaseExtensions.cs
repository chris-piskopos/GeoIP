using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Platform.Shared.Extensions;

/// <summary>
/// Database Extensions
/// </summary>
public static class DatabaseExtensions
{
    /// <summary>
    /// Add SQL Server Database
    /// </summary>
    /// <typeparam name="TContext">DbContext</typeparam>
    /// <param name="services">IServiceCollection</param>
    /// <param name="configuration">IConfiguration</param>
    /// <param name="name">Name</param>
    /// <param name="migrationsAssemblyName">Migrations Assembly Name</param>
    /// <returns>IServiceCollection</returns>
    /// <exception cref="Exception"></exception>
    public static IServiceCollection AddSqlServerDatabase<TContext>(this IServiceCollection services, IConfiguration configuration,
        string name, string? migrationsAssemblyName = null) where TContext : DbContext
    {
        // Get Connection String
        var connectionString = configuration.GetConnectionString(name);
        if (string.IsNullOrEmpty(connectionString))
            throw new Exception($"Connection string (name: {name}) was not found.");

        // Add DB Context
        services.AddDbContext<TContext>(options =>
        options
        .EnableSensitiveDataLogging()
        .UseSqlServer(connectionString, sqlOptions =>
        {
            sqlOptions.CommandTimeout(300);
            if (migrationsAssemblyName != null)
                sqlOptions.MigrationsAssembly(migrationsAssemblyName);
            //sqlOptions.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(30), errorNumbersToAdd: null);
        }));

        return services;
    }

    /// <summary>
    /// Add PostgreSQL Database
    /// </summary>
    /// <typeparam name="TContext">DbContext</typeparam>
    /// <param name="services">IServiceCollection</param>
    /// <param name="configuration">IConfiguration</param>
    /// <param name="name">Name</param>
    /// <param name="migrationsAssemblyName">Migrations Assembly Name</param>
    /// <returns>IServiceCollection</returns>
    /// <exception cref="Exception"></exception>
    public static IServiceCollection AddPostgreSQLDatabase<TContext>(this IServiceCollection services, IConfiguration configuration,
        string name, string? migrationsAssemblyName = null) where TContext : DbContext
    {
        // Get Connection String
        var connectionString = configuration.GetConnectionString(name);
        if (string.IsNullOrEmpty(connectionString))
            throw new Exception($"Connection string (name: {name}) was not found.");

        // Add DB Context
        services.AddDbContext<TContext>(options =>
        options
        .EnableSensitiveDataLogging()
        .UseNpgsql(connectionString, sqlOptions =>
        {
            sqlOptions.CommandTimeout(300);
            if (migrationsAssemblyName != null)
                sqlOptions.MigrationsAssembly(migrationsAssemblyName);
        }).UseSnakeCaseNamingConvention());

        return services;
    }
}
