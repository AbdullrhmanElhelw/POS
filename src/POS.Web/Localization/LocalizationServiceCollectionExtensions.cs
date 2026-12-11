using Microsoft.Extensions.Localization;

namespace POS.Web.Localization;

public static class LocalizationServiceCollectionExtensions
{
    public static IServiceCollection AddJsonLocalization(this IServiceCollection services)
    {
        services.AddSingleton<JsonLocalizationCatalog>();
        services.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();
        services.AddTransient(typeof(IStringLocalizer<>), typeof(StringLocalizer<>));
        return services;
    }
}
