using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Cash.Registers.Commands.CreateRegister;
using POS.Application.Modules.Cash.Shifts.Commands.OpenShift;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Application.Modules.Sales.Sales.Commands.CreateSale;
using POS.Application.Modules.Sales.Sales.Commands.VoidSale;
using POS.Application.Modules.Sales.Sales.Commands.VoidSaleItems;
using POS.Application.Modules.Sales.Sales.Queries.GetSale;
using POS.Domain.Inventory;
using POS.Domain.Sales;
using POS.UnitTests.Support;

namespace POS.UnitTests.Sales;

public class PartialVoidTests : IAsyncLifetime
{
    private TestApp _app = null!;
    private int _productId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _app.User.UserId = Guid.NewGuid();
        _productId = (await _app.Sender.Send(new CreateProductCommand
        {
            Name = "كفتة",
            Sku = "KOF",
            CategoryId = 1,
            UnitId = 1,
            PurchaseCost = 100,
            SellingPrice = 200,
        })).Value;
        await _app.Sender.Send(new PostStockMovementCommand
        {
            ProductId = _productId,
            WarehouseId = 1,
            Type = StockMovementType.OpeningBalance,
            Quantity = 10,
        });
        var register = (await _app.Sender.Send(new CreateRegisterCommand { Name = "R1" })).Value;
        await _app.Sender.Send(new OpenShiftCommand(register, 100));
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private async Task<int> SellAsync(decimal qty) =>
        (await _app.Sender.Send(new CreateSaleCommand
        {
            WarehouseId = 1,
            Lines = [new SaleLineRequest(_productId, qty, 0)],
            CashTendered = qty * 200,
            SubmissionId = Guid.NewGuid(),
        })).Value;

    private async Task<decimal> StockAsync()
    {
        await using var db = _app.NewContext();
        return await db.StockBalances.Where(b => b.ProductId == _productId).Select(b => b.Quantity).FirstAsync();
    }

    [Fact]
    public async Task Partial_void_reduces_remaining_quantity_records_void_item_and_restores_stock()
    {
        var saleId = await SellAsync(2m);
        Assert.Equal(8m, await StockAsync());

        var result = await _app.Sender.Send(new VoidSaleItemsCommand
        {
            SaleId = saleId,
            Reason = "إلغاء نصف كمية",
            Lines = [new VoidSaleItemRequest(_productId, 0.5m)],
        });

        Assert.True(result.IsSuccess);
        Assert.Equal(8.5m, await StockAsync());

        var sale = (await _app.Sender.Send(new GetSaleQuery(saleId))).Value!;
        Assert.Equal(100m, sale.VoidedItemsTotal);
        Assert.Single(sale.VoidItems!);
        Assert.Equal(0.5m, sale.VoidItems![0].Quantity);
        Assert.Equal(1.5m, sale.Items.Single().RemainingQuantity);
    }

    [Fact]
    public async Task Cannot_partial_void_more_than_remaining_quantity()
    {
        var saleId = await SellAsync(1m);

        var result = await _app.Sender.Send(new VoidSaleItemsCommand
        {
            SaleId = saleId,
            Reason = "كمية زائدة",
            Lines = [new VoidSaleItemRequest(_productId, 2m)],
        });

        Assert.False(result.IsSuccess);
        Assert.Contains(SalesErrors.ReturnQuantityExceeded, result.Errors);
        Assert.Equal(9m, await StockAsync());
    }

    [Fact]
    public async Task Partial_void_requires_reason()
    {
        var saleId = await SellAsync(1m);

        var result = await _app.Sender.Send(new VoidSaleItemsCommand
        {
            SaleId = saleId,
            Reason = "",
            Lines = [new VoidSaleItemRequest(_productId, 1m)],
        });

        Assert.False(result.IsSuccess);
        Assert.Contains(SalesErrors.VoidReasonRequired, result.Errors);
    }

    [Fact]
    public async Task Partial_void_fails_when_sale_is_already_voided()
    {
        var saleId = await SellAsync(1m);
        await _app.Sender.Send(new VoidSaleCommand(saleId, "إلغاء كامل"));

        var result = await _app.Sender.Send(new VoidSaleItemsCommand
        {
            SaleId = saleId,
            Reason = "محاولة بعد الإلغاء",
            Lines = [new VoidSaleItemRequest(_productId, 1m)],
        });

        Assert.False(result.IsSuccess);
        Assert.Contains(SalesErrors.VoidAlreadyDone, result.Errors);
    }
}
