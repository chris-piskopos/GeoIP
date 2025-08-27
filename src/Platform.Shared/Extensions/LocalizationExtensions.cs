using System.Text;
using System.Globalization;
using AspNetCore.Localizer.Json.Extensions;
using AspNetCore.Localizer.Json.JsonOptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Platform.Shared.Extensions;

public static class LocalizationExtensions
{
    public static IServiceCollection AddJSONLocalization(this IServiceCollection services, string[] languageCodes, string resourcesPath = "Resources")
    {
        // Language List
        //var supportedCultureList = new List<string> { "en", "el" };
        var supportedCultureList = languageCodes.ToList();

        // Add Json Localization
        services.AddJsonLocalization(options =>
        {
            var supportedCultureInfos = new HashSet<CultureInfo>();
            foreach (var cultureInfo in supportedCultureList)
                supportedCultureInfos.Add(new CultureInfo(cultureInfo));

            options.CacheDuration = TimeSpan.FromMinutes(30);
            options.ResourcesPath = resourcesPath;
            options.FileEncoding = Encoding.UTF8;
            options.LocalizationMode = LocalizationMode.I18n;
            options.SupportedCultureInfos = supportedCultureInfos;
            options.DefaultCulture = supportedCultureInfos.FirstOrDefault();

            var env = services.BuildServiceProvider().GetRequiredService<IHostEnvironment>();
            if (env.IsProduction())
                options.MissingTranslationLogBehavior = MissingTranslationLogBehavior.Ignore;

            //options.IgnoreJsonErrors = true;
        });

        // Add Localization Options
        services.Configure<RequestLocalizationOptions>(options =>
        {
            var supportedCultures = supportedCultureList.ToArray();

            options.SetDefaultCulture(supportedCultures[0])
            .AddSupportedCultures(supportedCultures)
            .AddSupportedUICultures(supportedCultures)
            .RequestCultureProviders =
            [
                new QueryStringRequestCultureProvider(),
                new AcceptLanguageHeaderRequestCultureProvider(),
            ];
        });

        return services;
    }
}
