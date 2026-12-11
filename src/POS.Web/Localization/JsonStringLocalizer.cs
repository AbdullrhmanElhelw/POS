using System.Globalization;
using Microsoft.Extensions.Localization;

namespace POS.Web.Localization;

/// <summary>Resolves UI text from the JSON catalog using the current UI culture of the request or circuit.</summary>
public sealed class JsonStringLocalizer(JsonLocalizationCatalog catalog) : IStringLocalizer
{
    public LocalizedString this[string name] => Resolve(name, []);

    public LocalizedString this[string name, params object[] arguments] => Resolve(name, arguments);

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
        catalog.All(CurrentCulture).Select(pair => new LocalizedString(pair.Key, pair.Value));

    private static string CurrentCulture => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

    private LocalizedString Resolve(string name, object[] arguments)
    {
        var text = catalog.Find(name, CurrentCulture);
        if (text is null)
        {
            return new LocalizedString(name, name, resourceNotFound: true);
        }

        return new LocalizedString(name, arguments.Length == 0 ? text : string.Format(CultureInfo.CurrentUICulture, text, arguments));
    }
}
