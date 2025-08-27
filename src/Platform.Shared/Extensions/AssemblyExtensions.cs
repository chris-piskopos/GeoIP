using System.Reflection;
using System.Runtime.Versioning;

namespace Platform.Shared.Extensions;

public static class AssemblyExtensions
{
    public static AssemblyInfo GetAssemblyInfo(this Assembly assembly)
    {
        var title = assembly.GetCustomAttribute<AssemblyTitleAttribute>()?.Title;
        var company = assembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company;
        var description = assembly.GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description;
        var product = assembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product;
        var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion?.Split("+")?.First() ?? "0.0.0";

        var scopeName = assembly.ManifestModule?.ScopeName;
        var location = assembly.Location;

        var filteredType = typeof(TargetFrameworkAttribute);
        var attribute = assembly.GetCustomAttribute(filteredType);
        var targetAttribute = (TargetFrameworkAttribute)attribute!;
        var targetFramework = new FrameworkName(targetAttribute?.FrameworkName!);
        var framework = targetFramework.FullName;

        var assemblyInfo = new AssemblyInfo(title, description, product, company, version, scopeName, location, framework);

        return assemblyInfo;
    }
}

public record AssemblyInfo(string? Title, string? Description, string? Product,
       string? Company, string? Version, string? ScopeName, string? Location, string? Framework);
