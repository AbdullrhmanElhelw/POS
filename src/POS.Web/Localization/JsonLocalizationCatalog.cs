using System.Collections.Concurrent;
using System.Text.Json;

namespace POS.Web.Localization;

/// <summary>Loads the JSON translation files (Localization/Locales/{culture}.json) once and serves lookups from memory.</summary>
public sealed class JsonLocalizationCatalog(IWebHostEnvironment environment)
{
    private readonly ConcurrentDictionary<string, IReadOnlyDictionary<string, string>> _cultures = new();

    /// <summary>Returns the text for a key in the culture, falling back to the default culture, or null when unknown.</summary>
    public string? Find(string key, string culture) =>
        Load(culture).GetValueOrDefault(key) ?? Load(SupportedCultures.Default).GetValueOrDefault(key);

    public IEnumerable<KeyValuePair<string, string>> All(string culture) => Load(culture);

    private IReadOnlyDictionary<string, string> Load(string culture) =>
        _cultures.GetOrAdd(culture, ReadFile);

    private IReadOnlyDictionary<string, string> ReadFile(string culture)
    {
        var path = Path.Combine(environment.ContentRootPath, "Localization", "Locales", $"{culture}.json");
        if (!File.Exists(path))
        {
            return new Dictionary<string, string>();
        }

        using var stream = File.OpenRead(path);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(stream) ?? [];
    }
}
