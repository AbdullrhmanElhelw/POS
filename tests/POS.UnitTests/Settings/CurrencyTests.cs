using System.Globalization;
using POS.Application.Modules.Settings;
using POS.Domain.Common;
using POS.Domain.Settings;

namespace POS.UnitTests.Settings;

public class CurrencyTests
{
    private static BusinessSettingsValues Values(string? code = "USD", bool before = true, int decimals = 2) =>
        new("Shop", 0m, null, "$", "INV", 100m, false, null, null, null, true, code, before, decimals);

    [Fact]
    public void Symbol_goes_after_the_amount_by_default()
    {
        var format = new CurrencyFormat("ج.م", "EGP", false, 2);

        Assert.Equal("1,234,567.50 ج.م", format.Format(1234567.5m, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void Symbol_can_go_before_and_decimals_are_rounded()
    {
        var format = new CurrencyFormat("$", "USD", true, 0);

        Assert.Equal("$ 1,235", format.Format(1234.5m, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void Settings_keep_the_chosen_currency()
    {
        var s = BusinessSettings.CreateDefault();
        s.Update(Values("usd", true, 3));

        Assert.Equal("USD", s.CurrencyCode);
        Assert.True(s.CurrencySymbolBefore);
        Assert.Equal(3, s.CurrencyDecimals);
    }

    [Theory]
    [InlineData("US")]
    [InlineData("U5D")]
    [InlineData("DOLLAR")]
    public void A_currency_code_must_be_three_letters(string code)
    {
        var s = BusinessSettings.CreateDefault();

        var ex = Assert.Throws<DomainException>(() => s.Update(Values(code)));
        Assert.Equal(SettingsErrors.CurrencyCodeInvalid, ex.Message);
    }

    [Fact]
    public void Decimals_stay_between_zero_and_three()
    {
        var s = BusinessSettings.CreateDefault();

        Assert.Throws<DomainException>(() => s.Update(Values(decimals: 4)));
    }
}
