using Microsoft.Extensions.Localization;

namespace POS.Web.Localization;

/// <summary>All UI text lives in one catalog, so every localizer shares the same instance.</summary>
public sealed class JsonStringLocalizerFactory(JsonLocalizationCatalog catalog) : IStringLocalizerFactory
{
    private readonly JsonStringLocalizer _localizer = new(catalog);

    public IStringLocalizer Create(Type resourceSource) => _localizer;

    public IStringLocalizer Create(string baseName, string location) => _localizer;
}
