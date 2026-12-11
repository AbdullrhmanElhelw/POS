using POS.Application.Modules.Cash.Registers.Commands.CreateRegister;
using POS.Application.Modules.Cash.Shifts.Commands.OpenShift;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Expenses.Categories.Commands.CreateExpenseCategory;
using POS.Application.Modules.Expenses.Expenses.Commands.RecordExpense;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Application.Modules.Reports.Queries.BalancesReport;
using POS.Application.Modules.Reports.Queries.ProfitReport;
using POS.Application.Modules.Reports.Queries.SalesReport;
using POS.Application.Modules.Reports.Queries.StockReport;
using POS.Application.Modules.Sales.Sales.Commands.CreateSale;
using POS.Application.Modules.Sales.Sales.Commands.ReturnSale;
using POS.Domain.Inventory;
using POS.UnitTests.Support;

namespace POS.UnitTests.Reports;

public class ReportsTests : IAsyncLifetime
{
    private TestApp _app = null!;
    private int _productId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _app.User.UserId = Guid.NewGuid();
        _productId = (await _app.Sender.Send(new CreateProductCommand { Name = "سكر", Sku = "SUG", CategoryId = 1, UnitId = 1, PurchaseCost = 6, SellingPrice = 10 })).Value;
        await _app.Sender.Send(new PostStockMovementCommand { ProductId = _productId, WarehouseId = 1, Type = StockMovementType.OpeningBalance, Quantity = 50 });
        var register = (await _app.Sender.Send(new CreateRegisterCommand { Name = "R1" })).Value;
        await _app.Sender.Send(new OpenShiftCommand(register, 100));
        var sale = await _app.Sender.Send(new CreateSaleCommand { WarehouseId = 1, Lines = [new SaleLineRequest(_productId, 10, 0)], CashTendered = 100 });
        await _app.Sender.Send(new ReturnSaleCommand { SaleId = sale.Value, Lines = [new ReturnLineRequest(_productId, 2, true)] });
        var category = (await _app.Sender.Send(new CreateExpenseCategoryCommand("إيجار"))).Value;
        await _app.Sender.Send(new RecordExpenseCommand { CategoryId = category, Amount = 15, Description = "x" });
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private static DateTime Today => DateTime.Today;

    [Fact]
    public async Task The_sales_report_subtracts_returns()
    {
        var report = (await _app.Sender.Send(new SalesReportQuery(Today, Today))).Value!;

        Assert.Equal(1, report.InvoiceCount);
        Assert.Equal(100, report.GrossSales);
        Assert.Equal(20, report.Returns);
        Assert.Equal(80, report.NetSales);
        Assert.Equal(100, report.CashReceived);
        Assert.Equal(8, report.TopProducts.Single().Quantity);
        Assert.Equal(80, report.TopProducts.Single().Revenue);
    }

    [Fact]
    public async Task The_profit_report_uses_the_cost_at_the_time_of_sale()
    {
        var report = (await _app.Sender.Send(new ProfitReportQuery(Today, Today))).Value!;

        Assert.Equal(80, report.Revenue);
        Assert.Equal(48, report.CostOfGoods);
        Assert.Equal(32, report.GrossProfit);
        Assert.Equal(15, report.Expenses);
        Assert.Equal(17, report.NetProfit);
    }

    [Fact]
    public async Task The_stock_report_values_stock_at_cost()
    {
        var report = (await _app.Sender.Send(new StockReportQuery())).Value!;

        Assert.Equal(42, report.Items.Single().Quantity);
        Assert.Equal(252, report.TotalCostValue);
    }

    [Fact]
    public async Task Balances_are_empty_when_nobody_owes_anything()
    {
        var report = (await _app.Sender.Send(new BalancesReportQuery())).Value!;

        Assert.Equal(0, report.Receivables);
        Assert.Equal(0, report.Payables);
    }

    [Fact]
    public async Task A_range_without_sales_gives_zeros()
    {
        var report = (await _app.Sender.Send(new SalesReportQuery(Today.AddDays(-10), Today.AddDays(-9)))).Value!;

        Assert.Equal(0, report.InvoiceCount);
        Assert.Empty(report.Daily);
    }
}
