using System.Globalization;

namespace POS.Application.Modules.Settings;

/// <summary>How the business writes an amount: the symbol, where it goes and how many decimals show.</summary>
public sealed record CurrencyFormat(string Symbol, string Code, bool SymbolBefore, int Decimals)
{
    public static CurrencyFormat Default { get; } = new("ج.م", "EGP", false, 2);

    public static CurrencyFormat From(BusinessSettingsDto settings) =>
        new(settings.CurrencySymbol, settings.CurrencyCode, settings.CurrencySymbolBefore, Math.Clamp(settings.CurrencyDecimals, 0, 3));

    /// <summary>The number alone, grouped and rounded to the business decimals.</summary>
    public string Number(decimal value, CultureInfo? culture = null) =>
        Math.Round(value, Decimals, MidpointRounding.AwayFromZero).ToString("N" + Decimals, culture ?? CultureInfo.CurrentCulture);

    /// <summary>The number with the symbol on the configured side.</summary>
    public string Format(decimal value, CultureInfo? culture = null) =>
        SymbolBefore ? $"{Symbol} {Number(value, culture)}" : $"{Number(value, culture)} {Symbol}";
}
