using POS.Application.Modules.Cash.Registers.Commands.CreateRegister;
using POS.Application.Modules.Cash.Shifts.Commands.OpenShift;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Application.Modules.Printing;
using POS.Application.Modules.Printing.Commands;
using POS.Application.Modules.Sales.Sales.Commands.CreateSale;
using POS.Application.Modules.Settings.Commands.UpdatePrinter;
using POS.Domain.Identity;
using POS.Domain.Inventory;
using POS.Domain.Settings;
using POS.UnitTests.Support;

namespace POS.UnitTests.Printing;

public class PrintingCommandTests : IAsyncLifetime
{
    private TestApp _app = null!;
    private int _saleId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _app.User.UserId = Guid.NewGuid();
        var product = (await _app.Sender.Send(new CreateProductCommand
        {
            Name = "سكر", Sku = "SUG", CategoryId = 1, UnitId = 1, PurchaseCost = 6, SellingPrice = 10,
        })).Value;
        await _app.Sender.Send(new PostStockMovementCommand { ProductId = product, WarehouseId = 1, Type = StockMovementType.OpeningBalance, Quantity = 50 });
        var register = (await _app.Sender.Send(new CreateRegisterCommand { Name = "R1" })).Value;
        await _app.Sender.Send(new OpenShiftCommand(register, 100));
        _saleId = (await _app.Sender.Send(new CreateSaleCommand
        {
            WarehouseId = 1, Lines = [new SaleLineRequest(product, 2, 0)], CashTendered = 20, SubmissionId = Guid.NewGuid(),
        })).Value;
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private Task ConfigureAsync(PrinterMode mode = PrinterMode.Network, bool raster = true, bool kick = false, int paper = 80) =>
        _app.Sender.Send(new UpdatePrinterCommand(mode, mode == PrinterMode.Browser ? null : "192.168.1.50:9100", paper, false, kick, raster));

    [Fact]
    public async Task Printing_without_a_printer_setup_is_refused()
    {
        var result = await _app.Sender.Send(new PrintSaleReceiptCommand(_saleId));

        Assert.Contains(PrinterException.NotConfigured, result.Errors);
        Assert.Empty(_app.Printer.Jobs);
    }

    [Fact]
    public async Task A_sale_is_sent_to_the_configured_printer_as_a_picture()
    {
        await ConfigureAsync();

        var result = await _app.Sender.Send(new PrintSaleReceiptCommand(_saleId));

        Assert.True(result.IsSuccess);
        var job = Assert.Single(_app.Printer.Jobs);
        Assert.Equal("192.168.1.50:9100", job.Config.Target);
        Assert.Equal(576, job.Config.Dots);
        Assert.Equal(new byte[] { 0x1B, 0x40 }, job.Data[..2]);
        Assert.Contains((byte)0x76, job.Data);
    }

    [Fact]
    public async Task The_text_mode_sends_the_invoice_number_as_plain_text()
    {
        await ConfigureAsync(raster: false);

        await _app.Sender.Send(new PrintSaleReceiptCommand(_saleId, Arabic: false));

        var text = System.Text.Encoding.ASCII.GetString(_app.Printer.Jobs.Single().Data);
        Assert.Contains("INV", text);
        Assert.Contains("Total", text);
    }

    [Fact]
    public async Task The_cash_drawer_is_opened_only_when_the_option_is_on()
    {
        await ConfigureAsync(kick: false);
        await _app.Sender.Send(new PrintSaleReceiptCommand(_saleId));
        await ConfigureAsync(kick: true);
        await _app.Sender.Send(new PrintSaleReceiptCommand(_saleId));

        byte[] kick = [0x1B, 0x70, 0, 25, 250];
        Assert.False(_app.Printer.Jobs[0].Data.AsSpan().IndexOf(kick) >= 0);
        Assert.True(_app.Printer.Jobs[1].Data.AsSpan().IndexOf(kick) >= 0);
    }

    [Fact]
    public async Task A_58_mm_printer_uses_a_narrower_picture()
    {
        await ConfigureAsync(paper: 58);

        await _app.Sender.Send(new PrintSaleReceiptCommand(_saleId));

        Assert.Equal(384, _app.Printer.Jobs.Single().Config.Dots);
    }

    [Fact]
    public async Task A_printer_failure_is_reported_and_does_not_throw()
    {
        await ConfigureAsync();
        _app.Printer.FailWith = PrinterException.ConnectFailed;

        var result = await _app.Sender.Send(new PrintSaleReceiptCommand(_saleId));

        Assert.Contains(PrinterException.ConnectFailed, result.Errors);
    }

    [Fact]
    public async Task An_unknown_sale_is_not_printed()
    {
        await ConfigureAsync();

        var result = await _app.Sender.Send(new PrintSaleReceiptCommand(9999));

        Assert.False(result.IsSuccess);
        Assert.Empty(_app.Printer.Jobs);
    }

    [Fact]
    public async Task The_test_print_uses_the_saved_settings()
    {
        await ConfigureAsync();

        var result = await _app.Sender.Send(new TestPrintCommand());

        Assert.True(result.IsSuccess);
        Assert.Single(_app.Printer.Jobs);
    }

    [Fact]
    public async Task The_test_print_needs_the_settings_permission()
    {
        await ConfigureAsync();
        _app.User.Permissions = [Permissions.SalesView];

        var result = await _app.Sender.Send(new TestPrintCommand());

        Assert.False(result.IsSuccess);
        Assert.Empty(_app.Printer.Jobs);
    }

    [Fact]
    public async Task Saving_printer_settings_needs_the_settings_permission()
    {
        _app.User.Permissions = [Permissions.SalesView];

        var result = await _app.Sender.Send(new UpdatePrinterCommand(PrinterMode.Network, "192.168.1.50", 80, false, false, true));

        Assert.False(result.IsSuccess);
        Assert.Equal(PrinterMode.Browser, (await _app.Sender.Send(new POS.Application.Modules.Settings.Queries.GetBusinessSettings.GetBusinessSettingsQuery())).Value!.PrinterMode);
    }

    [Fact]
    public async Task Invalid_printer_settings_return_an_error_instead_of_saving()
    {
        var result = await _app.Sender.Send(new UpdatePrinterCommand(PrinterMode.Network, "bad address", 80, false, false, true));

        Assert.Contains(SettingsErrors.PrinterTargetInvalid, result.Errors);
    }
}
