using System.Globalization;

namespace POS.Web.Localization;

public static class SupportedCultures
{
    public const string Default = "ar";

    public static readonly string[] All = ["ar", "en"];

    public static readonly CultureInfo[] CultureInfos = [.. All.Select(CreateCulture)];

    public static bool IsSupported(string? culture) =>
        culture is not null && All.Contains(culture, StringComparer.OrdinalIgnoreCase);

    private static CultureInfo CreateCulture(string name)
    {
        var info = (CultureInfo)new CultureInfo(name).Clone();
        info.NumberFormat.NumberDecimalSeparator = ".";
        info.NumberFormat.NumberGroupSeparator = ",";
        info.NumberFormat.CurrencyDecimalSeparator = ".";
        info.NumberFormat.CurrencyGroupSeparator = ",";
        return info;
    }
}
