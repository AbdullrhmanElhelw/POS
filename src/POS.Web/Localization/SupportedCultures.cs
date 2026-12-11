using System.Globalization;

namespace POS.Web.Localization;

public static class SupportedCultures
{
    public const string Default = "ar";

    public static readonly string[] All = ["ar", "en"];

    public static readonly CultureInfo[] CultureInfos = [.. All.Select(c => new CultureInfo(c))];

    public static bool IsSupported(string? culture) =>
        culture is not null && All.Contains(culture, StringComparer.OrdinalIgnoreCase);
}
