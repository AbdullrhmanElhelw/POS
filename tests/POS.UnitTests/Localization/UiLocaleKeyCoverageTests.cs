using System.Text.Json;
using System.Text.RegularExpressions;

namespace POS.UnitTests.Localization;

public sealed partial class UiLocaleKeyCoverageTests
{
    [GeneratedRegex(@"L\[""([A-Za-z0-9_.\-]+)""(?:\s*,|\])", RegexOptions.Compiled)]
    private static partial Regex StaticKeyPattern();

    [Fact]
    public void Every_static_localization_key_in_ui_components_exists_in_arabic_and_english_locales()
    {
        var root = FindSolutionRoot();
        var localesDir = Path.Combine(root, "src", "POS.Web", "Localization", "Locales");
        var componentsDir = Path.Combine(root, "src", "POS.Web", "Components");

        var ar = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(localesDir, "ar.json")))!;
        var en = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(localesDir, "en.json")))!;

        var missingAr = new SortedSet<string>(StringComparer.Ordinal);
        var missingEn = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var file in Directory.EnumerateFiles(componentsDir, "*.*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".razor", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".razor.cs", StringComparison.OrdinalIgnoreCase)))
        {
            var content = File.ReadAllText(file);
            foreach (Match match in StaticKeyPattern().Matches(content))
            {
                var key = match.Groups[1].Value;
                if (!ar.ContainsKey(key))
                {
                    missingAr.Add(key);
                }

                if (!en.ContainsKey(key))
                {
                    missingEn.Add(key);
                }
            }
        }

        Assert.True(missingAr.Count == 0, $"Missing Arabic keys: {string.Join(", ", missingAr)}");
        Assert.True(missingEn.Count == 0, $"Missing English keys: {string.Join(", ", missingEn)}");
    }

    private static string FindSolutionRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "POS.sln")))
        {
            dir = dir.Parent;
        }

        Assert.NotNull(dir);
        return dir.FullName;
    }
}
