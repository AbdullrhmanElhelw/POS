using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Cash.Registers.Commands.CreateRegister;
using POS.Application.Modules.Cash.Shifts.Commands.OpenShift;
using POS.Application.Modules.Cash.Shifts.Queries.GetShift;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Customers.Customers.Commands.CreateCustomer;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Application.Modules.Inventory.Stock.Queries.GetWarehouseStock;
using POS.Application.Modules.Inventory.Warehouses.Commands.CreateWarehouse;
using POS.Application.Modules.Customers.Customers.Queries.GetCustomer;
using POS.Application.Modules.Settings.Commands.UpdateBusinessSettings;
using POS.Application.Modules.Sales.Sales.Commands.CreateSale;
using POS.Application.Modules.Sales.Sales.Commands.ReturnSale;
using POS.Application.Modules.Sales.Sales.Commands.VoidSale;
using POS.Application.Modules.Sales.Sales.Queries.GetSale;
using POS.Application.Modules.Sales.Sales.Queries.SearchSales;
using POS.Application.Common.Results;
using POS.Domain.Cash;
using POS.Domain.Customers;
using POS.Domain.Identity;
using POS.Domain.Inventory;
using POS.Domain.Sales;
using POS.UnitTests.Support;

namespace POS.UnitTests.Sales;

public class SalesCommandTests : IAsyncLifetime
{
    private TestApp _app = null!;
    private int _productId;
    private int _shiftId;
    private int _customerId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _app.User.UserId = Guid.NewGuid();
        _productId = (await _app.Sender.Send(new CreateProductCommand
        {
            Name = "سكر", Sku = "SUG", CategoryId = 1, UnitId = 1, PurchaseCost = 6, SellingPrice = 10,
        })).Value;
        await _app.Sender.Send(new PostStockMovementCommand { ProductId = _productId, WarehouseId = 1, Type = StockMovementType.OpeningBalance, Quantity = 50 });
        var register = (await _app.Sender.Send(new CreateRegisterCommand { Name = "R1" })).Value;
        _shiftId = (await _app.Sender.Send(new OpenShiftCommand(register, 100))).Value;
        _customerId = (await _app.Sender.Send(new CreateCustomerCommand { Name = "عميل", CreditLimit = 100 })).Value;
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private CreateSaleCommand Sale(decimal qty = 3, decimal cash = 30, decimal card = 0, decimal credit = 0, decimal discount = 0, int? customer = null) => new()
    {
        WarehouseId = 1,
        CustomerId = customer,
        Lines = [new SaleLineRequest(_productId, qty, 0)],
        InvoiceDiscount = discount,
        CashTendered = cash,
        CardAmount = card,
        CreditAmount = credit,
    };

    private async Task<decimal> StockAsync()
    {
        await using var db = _app.NewContext();
        return await db.StockBalances.Where(b => b.ProductId == _productId && b.WarehouseId == 1).Select(b => b.Quantity).FirstAsync();
    }

    [Fact]
    public async Task A_line_discount_on_a_product_that_forbids_it_is_rejected()
    {
        var other = (await _app.Sender.Send(new CreateProductCommand
        {
            Name = "ثابت", Sku = "FIX", CategoryId = 1, UnitId = 1, PurchaseCost = 6, SellingPrice = 10, DiscountAllowed = false, TaxRatePercent = 0,
        })).Value;
        await _app.Sender.Send(new PostStockMovementCommand { ProductId = other, WarehouseId = 1, Type = StockMovementType.OpeningBalance, Quantity = 5 });

        var result = await _app.Sender.Send(new CreateSaleCommand
        {
            WarehouseId = 1, Lines = [new SaleLineRequest(other, 1, 2)], CashTendered = 10,
        });

        Assert.Contains(SalesErrors.ProductDiscountNotAllowed, result.Errors);
    }

    [Fact]
    public async Task Voiding_a_cash_sale_restocks_everything_and_takes_the_cash_back()
    {
        var id = (await _app.Sender.Send(Sale(qty: 3, cash: 50))).Value;

        var result = await _app.Sender.Send(new VoidSaleCommand(id, "غلط في الإدخال"));
        var sale = (await _app.Sender.Send(new GetSaleQuery(id))).Value!;
        var shift = (await _app.Sender.Send(new GetShiftQuery(_shiftId))).Value!;

        Assert.True(result.IsSuccess);
        Assert.Equal(50, await StockAsync());
        Assert.Equal(SaleStatus.Cancelled, sale.Status);
        Assert.Equal(100, shift.ExpectedAmount);
    }

    [Fact]
    public async Task Voiding_a_credit_sale_wipes_the_customer_debt()
    {
        var id = (await _app.Sender.Send(Sale(qty: 5, cash: 0, credit: 50, customer: _customerId))).Value;

        var result = await _app.Sender.Send(new VoidSaleCommand(id, "إلغاء"));
        var balance = (await _app.Sender.Send(new GetCustomerQuery(_customerId))).Value!.Balance;

        Assert.True(result.IsSuccess);
        Assert.Equal(0, balance);
    }

    [Fact]
    public async Task A_sale_can_only_be_voided_once_and_needs_a_reason()
    {
        var id = (await _app.Sender.Send(Sale(qty: 1, cash: 10))).Value;

        var noReason = await _app.Sender.Send(new VoidSaleCommand(id, " "));
        var first = await _app.Sender.Send(new VoidSaleCommand(id, "x"));
        var second = await _app.Sender.Send(new VoidSaleCommand(id, "x"));

        Assert.Contains(SalesErrors.VoidReasonRequired, noReason.Errors);
        Assert.True(first.IsSuccess);
        Assert.Contains(SalesErrors.VoidAlreadyDone, second.Errors);
        Assert.Equal(50, await StockAsync());
    }

    [Fact]
    public async Task A_sale_with_a_return_cannot_be_voided_and_a_voided_sale_cannot_be_returned()
    {
        var returned = (await _app.Sender.Send(Sale(qty: 3, cash: 30))).Value;
        await _app.Sender.Send(new ReturnSaleCommand { SaleId = returned, Lines = [new ReturnLineRequest(_productId, 1, true)] });
        var voided = (await _app.Sender.Send(Sale(qty: 1, cash: 10))).Value;
        await _app.Sender.Send(new VoidSaleCommand(voided, "x"));

        var voidAfterReturn = await _app.Sender.Send(new VoidSaleCommand(returned, "x"));
        var returnAfterVoid = await _app.Sender.Send(new ReturnSaleCommand { SaleId = voided, Lines = [new ReturnLineRequest(_productId, 1, true)] });

        Assert.Contains(SalesErrors.VoidHasReturns, voidAfterReturn.Errors);
        Assert.Contains(SalesErrors.SaleVoided, returnAfterVoid.Errors);
    }

    [Fact]
    public async Task Voiding_needs_the_cancel_permission()
    {
        var id = (await _app.Sender.Send(Sale(qty: 1, cash: 10))).Value;
        _app.User.Permissions = Permissions.All.Where(p => p != Permissions.SalesCancel).ToArray();

        var result = await _app.Sender.Send(new VoidSaleCommand(id, "x"));

        Assert.False(result.IsSuccess);
        Assert.Equal(SaleStatus.Completed, (await _app.Sender.Send(new GetSaleQuery(id))).Value!.Status);
    }

    [Fact]
    public async Task A_cash_sale_issues_stock_and_puts_cash_in_the_shift()
    {
        var result = await _app.Sender.Send(Sale(qty: 3, cash: 50));
        var sale = (await _app.Sender.Send(new GetSaleQuery(result.Value))).Value!;
        var shift = (await _app.Sender.Send(new GetShiftQuery(_shiftId))).Value!;

        Assert.True(result.IsSuccess);
        Assert.Equal(47, await StockAsync());
        Assert.Equal(30, sale.Total);
        Assert.Equal(20, sale.ChangeGiven);
        Assert.Equal(130, shift.ExpectedAmount);
        Assert.Equal(CashMovementType.Sale, shift.Movements.Single().Type);
    }

    [Fact]
    public async Task The_price_comes_from_the_catalog_not_from_the_caller()
    {
        var result = await _app.Sender.Send(Sale(qty: 1, cash: 10));
        var sale = (await _app.Sender.Send(new GetSaleQuery(result.Value))).Value!;

        Assert.Equal(10, sale.Items.Single().UnitPrice);
    }

    [Fact]
    public async Task Submitting_the_same_sale_twice_creates_one_invoice_and_one_stock_issue()
    {
        var command = Sale(qty: 2, cash: 20) with { SubmissionId = Guid.NewGuid() };

        var first = await _app.Sender.Send(command);
        var second = await _app.Sender.Send(command);

        Assert.True(first.IsSuccess);
        Assert.Equal(first.Value, second.Value);
        Assert.Equal(48, await StockAsync());
    }

    [Fact]
    public async Task A_sale_needs_an_open_shift()
    {
        _app.User.UserId = Guid.NewGuid();

        var result = await _app.Sender.Send(Sale());

        Assert.Contains(CashErrors.NoOpenShift, result.Errors);
        Assert.Equal(50, await StockAsync());
    }

    [Fact]
    public async Task Selling_from_a_warehouse_without_stock_names_the_warehouse_and_where_the_stock_is()
    {
        var other = (await _app.Sender.Send(new CreateWarehouseCommand { Name = "المالتي ميديا", Code = "MM" })).Value;

        var result = await _app.Sender.Send(Sale(qty: 3, cash: 30) with { WarehouseId = other });

        Assert.False(result.IsSuccess);
        var error = Assert.Single(result.Errors);
        var parts = error.Split('|');
        Assert.Equal("Stock.InsufficientElsewhere", parts[0]);
        Assert.Equal("المالتي ميديا", parts[2]);
        Assert.Equal("0", parts[3]);   // available there
        Assert.Equal("3", parts[4]);   // required
        Assert.Equal("50", parts[6]);  // what the other warehouse holds
        Assert.Equal(50, await StockAsync());
    }

    [Fact]
    public async Task The_error_for_a_short_warehouse_with_no_stock_anywhere_has_no_hint()
    {
        var result = await _app.Sender.Send(Sale(qty: 51, cash: 1000));

        var parts = Assert.Single(result.Errors).Split('|');
        Assert.Equal("Stock.InsufficientDetail", parts[0]);
        Assert.Equal("50", parts[3]);
        Assert.Equal("51", parts[4]);
    }

    [Fact]
    public async Task The_pos_can_read_the_quantity_on_hand_per_warehouse()
    {
        var other = (await _app.Sender.Send(new CreateWarehouseCommand { Name = "ثاني", Code = "W2" })).Value;

        var first = (await _app.Sender.Send(new GetWarehouseStockQuery(1, [_productId]))).Value!;
        var second = (await _app.Sender.Send(new GetWarehouseStockQuery(other, [_productId]))).Value!;

        Assert.Equal(50, first[_productId]);
        Assert.False(second.ContainsKey(_productId));
    }

    [Fact]
    public async Task Selling_more_than_the_stock_fails_and_changes_nothing()
    {
        var result = await _app.Sender.Send(Sale(qty: 51, cash: 1000));

        Assert.False(result.IsSuccess);
        Assert.Equal(50, await StockAsync());
        Assert.Equal(0, (await _app.Sender.Send(new SearchSalesQuery())).Value!.TotalCount);
    }

    [Fact]
    public async Task Credit_sales_are_limited_by_permission_and_credit_limit_and_post_to_the_customer_account()
    {
        var ok = await _app.Sender.Send(Sale(qty: 5, cash: 0, credit: 50, customer: _customerId));
        var tooMuch = await _app.Sender.Send(Sale(qty: 6, cash: 0, credit: 60, customer: _customerId));
        var balance = (await _app.Sender.Send(new GetCustomerQuery(_customerId))).Value!.Balance;

        Assert.True(ok.IsSuccess);
        Assert.Contains(CustomerErrors.CreditLimitExceeded, tooMuch.Errors);
        Assert.Equal(50, balance);
        Assert.Equal(45, await StockAsync());

        _app.User.Permissions = Permissions.All.Where(p => p != Permissions.SalesCredit).ToArray();
        var denied = await _app.Sender.Send(Sale(qty: 1, cash: 0, credit: 10, customer: _customerId));
        Assert.Contains(SalesErrors.CreditNotAllowed, denied.Errors);
    }

    [Fact]
    public async Task Discounts_need_their_own_permission()
    {
        _app.User.Permissions = Permissions.All.Where(p => p != Permissions.SalesApplyDiscount).ToArray();

        var denied = await _app.Sender.Send(Sale(discount: 5));
        _app.User.Permissions = Permissions.All;
        var allowed = await _app.Sender.Send(Sale(qty: 3, cash: 25, discount: 5));

        Assert.Contains(SalesErrors.DiscountNotAllowed, denied.Errors);
        Assert.Equal(25, (await _app.Sender.Send(new GetSaleQuery(allowed.Value))).Value!.Total);
    }

    [Fact]
    public async Task Tax_is_added_from_the_settings()
    {
        await _app.Sender.Send(new UpdateBusinessSettingsCommand("متجر", 10, null));

        var result = await _app.Sender.Send(Sale(qty: 10, cash: 200));
        var sale = (await _app.Sender.Send(new GetSaleQuery(result.Value))).Value!;

        Assert.Equal(10, sale.TaxAmount);
        Assert.Equal(110, sale.Total);
    }

    [Fact]
    public async Task Users_without_the_permission_are_refused()
    {
        _app.User.Permissions = [Permissions.SalesView];

        Assert.False((await _app.Sender.Send(Sale())).IsSuccess);
    }
}
