using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Cash.Registers.Commands.CreateRegister;
using POS.Application.Modules.Cash.Shifts.Commands.OpenShift;
using POS.Application.Modules.Cash.Shifts.Queries.GetShift;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Customers.Customers.Commands.CreateCustomer;
using POS.Application.Modules.Customers.Customers.Queries.GetCustomer;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Application.Modules.Sales.Sales.Commands.CreateSale;
using POS.Application.Modules.Sales.Sales.Commands.ReturnSale;
using POS.Application.Modules.Sales.Sales.Queries.GetSale;
using POS.Domain.Cash;
using POS.Domain.Inventory;
using POS.Domain.Sales;
using POS.UnitTests.Support;

namespace POS.UnitTests.Sales;

public class SalesReturnTests : IAsyncLifetime
{
    private TestApp _app = null!;
    private int _productId;
    private int _shiftId;
    private int _customerId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _app.User.UserId = Guid.NewGuid();
        _productId = (await _app.Sender.Send(new CreateProductCommand { Name = "سكر", Sku = "SUG", CategoryId = 1, UnitId = 1, PurchaseCost = 6, SellingPrice = 10 })).Value;
        await _app.Sender.Send(new PostStockMovementCommand { ProductId = _productId, WarehouseId = 1, Type = StockMovementType.OpeningBalance, Quantity = 50 });
        var register = (await _app.Sender.Send(new CreateRegisterCommand { Name = "R1" })).Value;
        _shiftId = (await _app.Sender.Send(new OpenShiftCommand(register, 100))).Value;
        _customerId = (await _app.Sender.Send(new CreateCustomerCommand { Name = "عميل", CreditLimit = 500 })).Value;
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private async Task<int> SellAsync(decimal qty, decimal cash, decimal credit = 0, int? customer = null) =>
        (await _app.Sender.Send(new CreateSaleCommand
        {
            WarehouseId = 1, CustomerId = customer, Lines = [new SaleLineRequest(_productId, qty, 0)], CashTendered = cash, CreditAmount = credit,
        })).Value;

    private async Task<decimal> StockAsync()
    {
        await using var db = _app.NewContext();
        return await db.StockBalances.Where(b => b.ProductId == _productId).Select(b => b.Quantity).FirstAsync();
    }

    [Fact]
    public async Task A_partial_cash_return_restocks_and_pays_from_the_shift()
    {
        var saleId = await SellAsync(5, 50);
        var result = await _app.Sender.Send(new ReturnSaleCommand { SaleId = saleId, Lines = [new ReturnLineRequest(_productId, 2, true)] });
        var sale = (await _app.Sender.Send(new GetSaleQuery(saleId))).Value!;
        var shift = (await _app.Sender.Send(new GetShiftQuery(_shiftId))).Value!;

        Assert.True(result.IsSuccess);
        Assert.Equal(47, await StockAsync());
        Assert.Equal(SaleStatus.PartiallyReturned, sale.Status);
        Assert.Equal(20, sale.ReturnedTotal);
        Assert.Equal(130, shift.ExpectedAmount);
        Assert.Contains(shift.Movements, m => m.Type == CashMovementType.Refund && Math.Abs(m.Amount) == 20);
    }

    [Fact]
    public async Task A_damaged_item_is_refunded_but_not_restocked()
    {
        var saleId = await SellAsync(2, 20);
        await _app.Sender.Send(new ReturnSaleCommand { SaleId = saleId, Lines = [new ReturnLineRequest(_productId, 2, false)] });

        Assert.Equal(48, await StockAsync());
        Assert.Equal(SaleStatus.Returned, (await _app.Sender.Send(new GetSaleQuery(saleId))).Value!.Status);
    }

    [Fact]
    public async Task You_cannot_return_more_than_was_sold()
    {
        var saleId = await SellAsync(2, 20);
        await _app.Sender.Send(new ReturnSaleCommand { SaleId = saleId, Lines = [new ReturnLineRequest(_productId, 1, true)] });
        var result = await _app.Sender.Send(new ReturnSaleCommand { SaleId = saleId, Lines = [new ReturnLineRequest(_productId, 2, true)] });

        Assert.False(result.IsSuccess);
        Assert.Contains(SalesErrors.ReturnQuantityExceeded, result.Errors);
        Assert.Equal(49, await StockAsync());
    }

    [Fact]
    public async Task Returning_a_credit_sale_reduces_what_the_customer_owes()
    {
        var saleId = await SellAsync(4, 0, credit: 40, customer: _customerId);
        var result = await _app.Sender.Send(new ReturnSaleCommand { SaleId = saleId, Lines = [new ReturnLineRequest(_productId, 1, true)] });
        var customer = (await _app.Sender.Send(new GetCustomerQuery(_customerId))).Value!;
        var shift = (await _app.Sender.Send(new GetShiftQuery(_shiftId))).Value!;

        Assert.True(result.IsSuccess);
        Assert.Equal(30, customer.Balance);
        Assert.Equal(100, shift.ExpectedAmount);
    }

    [Fact]
    public async Task A_refund_to_the_account_needs_a_customer()
    {
        var saleId = await SellAsync(2, 20);
        var result = await _app.Sender.Send(new ReturnSaleCommand { SaleId = saleId, Method = RefundMethod.Account, Lines = [new ReturnLineRequest(_productId, 1, true)] });

        Assert.Contains(SalesErrors.ReturnNeedsCustomer, result.Errors);
    }

    [Fact]
    public async Task Returning_without_any_quantity_is_rejected()
    {
        var saleId = await SellAsync(2, 20);
        var result = await _app.Sender.Send(new ReturnSaleCommand { SaleId = saleId, Lines = [new ReturnLineRequest(_productId, 0, true)] });

        Assert.Contains(SalesErrors.ReturnNothing, result.Errors);
    }
}
