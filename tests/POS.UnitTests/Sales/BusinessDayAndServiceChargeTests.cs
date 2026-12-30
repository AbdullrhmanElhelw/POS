using POS.Application.Modules.Cash.BusinessDay;
using POS.Application.Modules.Cash.Registers.Commands.CreateRegister;
using POS.Application.Modules.Cash.Shifts.Queries.GetMyOpenShift;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Application.Modules.Printing.Commands;
using POS.Application.Modules.Sales.Sales.Commands.CreateSale;
using POS.Application.Modules.Sales.Sales.Queries.GetSale;
using POS.Application.Modules.Settings.Commands.UpdateBusinessSettings;
using POS.Application.Modules.Settings.Commands.UpdatePrinter;
using POS.Application.Modules.Settings.Queries.GetBusinessSettings;
using POS.Domain.Catalog;
using POS.Domain.Inventory;
using POS.Domain.Sales;
using POS.Domain.Settings;
using POS.UnitTests.Support;

namespace POS.UnitTests.Sales;

public sealed class BusinessDayAndServiceChargeTests : IAsyncLifetime
{
    private TestApp _app = null!;
    private int _productId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _app.User.UserId = Guid.NewGuid();
        await _app.Sender.Send(new CreateRegisterCommand { Name = "الكاشير الرئيسي" });
        _productId = (await _app.Sender.Send(new CreateProductCommand
        {
            Name = "برجر لحم",
            CategoryId = 1,
            UnitId = 1,
            SellingPrice = 100m,
        })).Value;

        await _app.Sender.Send(new PostStockMovementCommand
        {
            ProductId = _productId,
            WarehouseId = 1,
            Type = StockMovementType.OpeningBalance,
            Quantity = 50m,
        });
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public async Task Daily_close_mode_shares_open_day_across_users_prints_summary_and_advances_date()
    {
        await _app.Sender.Send(new UpdateBusinessSettingsCommand(
            "مطعم السعادة", 14m, null, WorkMode: WorkMode.DailyClose, TaxEnabled: false));
        await _app.Sender.Send(new UpdatePrinterCommand(PrinterMode.Network, "192.168.1.20:9100", 80, false, false, false));

        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();

        _app.User.UserId = userA;
        _app.User.UserName = "cashier.a";
        var startResult = await _app.Sender.Send(new StartBusinessDayCommand(OpeningAmount: 500m));
        Assert.True(startResult.IsSuccess);
        var shiftId = startResult.Value;

        // Second user logs in with their own account without opening a separate shift.
        _app.User.UserId = userB;
        _app.User.UserName = "cashier.b";

        var openShift = await _app.Sender.Send(new GetMyOpenShiftQuery());
        Assert.True(openShift.IsSuccess);
        Assert.Equal(shiftId, openShift.Value!.Id);

        var saleResult = await _app.Sender.Send(new CreateSaleCommand
        {
            WarehouseId = 1,
            Lines = [new SaleLineRequest(_productId, 2m, 0m)],
            CashTendered = 200m,
            OrderType = OrderType.Takeaway,
        });
        Assert.True(saleResult.IsSuccess);

        var saleDto = (await _app.Sender.Send(new GetSaleQuery(saleResult.Value))).Value!;
        Assert.Equal("cashier.b", saleDto.CashierName);

        var closeResult = await _app.Sender.Send(new CloseBusinessDayCommand(shiftId, 700m));
        Assert.True(closeResult.IsSuccess);
        var closed = closeResult.Value!;
        Assert.Equal(closed.ClosedBusinessDate.AddDays(1), closed.NextBusinessDate);

        var updatedSettings = (await _app.Sender.Send(new GetBusinessSettingsQuery())).Value!;
        Assert.Equal(closed.NextBusinessDate, updatedSettings.CurrentBusinessDate);

        var printResult = await _app.Sender.Send(new PrintBusinessDaySummaryCommand(
            shiftId, closed.ClosedBusinessDate, closed.NextBusinessDate, Arabic: true));
        Assert.True(printResult.IsSuccess);
        Assert.Single(_app.Printer.Jobs);
    }

    [Fact]
    public async Task Tax_toggle_and_dine_in_service_charge_apply_correctly_by_order_type()
    {
        await _app.Sender.Send(new UpdateBusinessSettingsCommand(
            "مطعم السعادة",
            TaxRatePercent: 14m,
            ReceiptFooter: null,
            WorkMode: WorkMode.Shifts,
            ActivePriceTier: PriceTier.Tier1,
            TaxEnabled: false,
            ServiceChargeEnabled: true,
            ServiceChargePercent: 12m));

        var start = await _app.Sender.Send(new StartBusinessDayCommand(OpeningAmount: 100m));
        Assert.True(start.IsSuccess);

        var takeawayId = (await _app.Sender.Send(new CreateSaleCommand
        {
            WarehouseId = 1,
            Lines = [new SaleLineRequest(_productId, 1m, 0m)],
            CashTendered = 100m,
            OrderType = OrderType.Takeaway,
        })).Value;

        var takeaway = (await _app.Sender.Send(new GetSaleQuery(takeawayId))).Value!;
        Assert.Equal(0m, takeaway.TaxAmount);
        Assert.Equal(0m, takeaway.ServiceChargeAmount);
        Assert.Equal(100m, takeaway.Total);

        var dineInId = (await _app.Sender.Send(new CreateSaleCommand
        {
            WarehouseId = 1,
            Lines = [new SaleLineRequest(_productId, 1m, 0m)],
            CashTendered = 112m,
            OrderType = OrderType.DineIn,
            TableName = "T1",
        })).Value;

        var dineIn = (await _app.Sender.Send(new GetSaleQuery(dineInId))).Value!;
        Assert.Equal(0m, dineIn.TaxAmount);
        Assert.Equal(12m, dineIn.ServiceChargeRate);
        Assert.Equal(12m, dineIn.ServiceChargeAmount);
        Assert.Equal(112m, dineIn.Total);
    }

    [Fact]
    public async Task Print_sale_kitchen_tickets_only_sends_to_kitchen_printer()
    {
        await _app.Sender.Send(new UpdatePrinterCommand(
            PrinterMode.Network, "192.168.1.20:9100", 80, false, false, false,
            PrinterMode.Network, "192.168.1.30:9100"));

        await _app.Sender.Send(new StartBusinessDayCommand(OpeningAmount: 0m));
        var saleId = (await _app.Sender.Send(new CreateSaleCommand
        {
            WarehouseId = 1,
            Lines = [new SaleLineRequest(_productId, 1m, 0m, Note: "بدون بصل")],
            CashTendered = 100m,
            OrderType = OrderType.Takeaway,
        })).Value;

        var printResult = await _app.Sender.Send(new PrintSaleReceiptCommand(
            saleId, Arabic: true, PrintReceipt: false, PrintKitchen: true));

        Assert.True(printResult.IsSuccess);
        var job = Assert.Single(_app.Printer.Jobs);
        Assert.Equal("192.168.1.30:9100", job.Config.Target);
    }
}
