using System.Reflection;
using Microsoft.Extensions.Configuration;
using Env = Platform.Shared.Constants.EnvironmentNames;

namespace Platform.Shared.Extensions;

/// <summary>
/// Configuration Extensions
/// </summary>
public static class ConfigurationExtensions
{
    /// <summary>
    /// Create Default Configuration Builder
    /// </summary>
    /// <param name="dotnetEnvironmentName">Environment Name</param>
    /// <returns>IConfigurationBuilder</returns>
    public static IConfigurationBuilder CreateDefaultConfigurationBuilder(string dotnetEnvironmentName = Env.DOTNET_ENVIRONMENT)
    {
        var environmentName = Environment.GetEnvironmentVariable(dotnetEnvironmentName);
        return CreateDefaultConfigurationBuilder(Directory.GetCurrentDirectory(), environmentName!);
    }

    /// <summary>
    /// Create Default Configuration Builder
    /// </summary>
    /// <param name="basePath">Base Path</param>
    /// <param name="dotnetEnvironmentName">Environment Name</param>
    /// <returns></returns>
    public static IConfigurationBuilder CreateDefaultConfigurationBuilder(string basePath, string dotnetEnvironmentName)
    {
        var builder = new ConfigurationBuilder()
       .SetBasePath(basePath)
       .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
       .AddJsonFile($"appsettings.{dotnetEnvironmentName ?? "Production"}.json", optional: true, reloadOnChange: true)
       .AddEnvironmentVariables();
        return builder;
    }

    /// <summary>
    /// Gets a configuration section with the specified type.
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="configuration">IConfiguration</param>
    /// <returns>Type</returns>
    public static T GetSectionOf<T>(this IConfiguration configuration)
    {
        var configurationSection = configuration.GetSection(typeof(T).Name).Get<T>();
        return configurationSection == null
            ? throw new NullReferenceException($"The configuration section {typeof(T).Name} was not found in the config file.")
            : configurationSection;
    }

    /// <summary>
    /// Add Multiple Json Files
    /// </summary>
    /// <param name="configuration"></param>
    /// <param name="path"></param>
    /// <param name="prefix"></param>
    /// <returns></returns>
    public static IConfigurationBuilder AddMultipleJsonFiles(this IConfigurationBuilder configuration, string path, string prefix)
    {
        string[] files = Directory.GetFiles(path, $"{prefix}-*.json");
        foreach (var item in files)
            configuration.AddJsonFile(item);
        return configuration;
    }

    /// <summary>
    /// Add Multiple Embedded Json Files
    /// </summary>
    /// <param name="configuration"></param>
    /// <param name="assembly"></param>
    public static void AddMultipleEmbeddedJsonFiles(this IConfigurationBuilder configuration, Assembly assembly)
    {
        var resourceNames = assembly.GetManifestResourceNames();
        if (resourceNames.Length == 0) return;

        foreach (var resourceName in resourceNames)
        {
            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream != null)
                configuration.AddJsonStream(stream);
        }
    }
}
