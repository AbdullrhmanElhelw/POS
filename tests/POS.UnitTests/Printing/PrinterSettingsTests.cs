using POS.Domain.Common;
using POS.Domain.Settings;

namespace POS.UnitTests.Printing;

public class PrinterSettingsTests
{
    private static BusinessSettings Settings() => BusinessSettings.CreateDefault();

    [Fact]
    public void A_new_shop_prints_through_the_browser()
    {
        var s = Settings();

        Assert.Equal(PrinterMode.Browser, s.PrinterMode);
        Assert.Equal(80, s.PrinterPaperMm);
        Assert.False(s.PrintAfterSale);
    }

    [Fact]
    public void A_windows_printer_needs_a_name()
    {
        var error = Assert.Throws<DomainException>(() => Settings().SetPrinter(PrinterMode.Windows, "  ", 80, false, false, true));

        Assert.Equal(SettingsErrors.PrinterTargetRequired, error.Message);
    }

    [Theory]
    [InlineData("192.168.1.50:9100", "192.168.1.50", 9100)]
    [InlineData("192.168.1.50", "192.168.1.50", 9100)]
    [InlineData("printer.local:515", "printer.local", 515)]
    public void Network_addresses_are_parsed(string input, string host, int port)
    {
        Assert.True(PrinterAddress.TryParse(input, out var h, out var p));
        Assert.Equal(host, h);
        Assert.Equal(port, p);
    }

    [Theory]
    [InlineData("")]
    [InlineData("a b")]
    [InlineData(":9100")]
    [InlineData("host:0")]
    [InlineData("host:70000")]
    [InlineData("host:abc")]
    public void Bad_network_addresses_are_rejected(string input)
    {
        Assert.False(PrinterAddress.TryParse(input, out _, out _));
        Assert.Throws<DomainException>(() => Settings().SetPrinter(PrinterMode.Network, input, 80, false, false, true));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(70)]
    [InlineData(100)]
    public void Only_58_and_80_mm_paper_is_allowed(int paper)
    {
        var error = Assert.Throws<DomainException>(() => Settings().SetPrinter(PrinterMode.Windows, "XP-80", paper, false, false, true));

        Assert.Equal(SettingsErrors.PrinterPaperInvalid, error.Message);
    }

    [Fact]
    public void Switching_back_to_the_browser_clears_the_target_and_the_printer_options()
    {
        var s = Settings();
        s.SetPrinter(PrinterMode.Windows, "XP-80", 58, true, true, false);
        s.SetPrinter(PrinterMode.Browser, "XP-80", 58, true, true, false);

        Assert.Null(s.PrinterTarget);
        Assert.False(s.PrintAfterSale);
        Assert.False(s.KickDrawer);
    }

    [Fact]
    public void A_serial_printer_keeps_its_port_and_options()
    {
        var s = Settings();
        s.SetPrinter(PrinterMode.Serial, " COM3:115200 ", 58, true, true, false);

        Assert.Equal("COM3:115200", s.PrinterTarget);
        Assert.Equal(58, s.PrinterPaperMm);
        Assert.True(s.PrintAfterSale);
        Assert.True(s.KickDrawer);
        Assert.False(s.PrinterRaster);
    }
}
