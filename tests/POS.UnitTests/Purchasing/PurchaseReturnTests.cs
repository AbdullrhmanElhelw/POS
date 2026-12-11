using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Application.Modules.Purchasing.Suppliers.Commands.CreateSupplier;
using POS.Application.Modules.Purchasing.Suppliers.Commands.ReturnPurchase;
using POS.Application.Modules.Purchasing.Suppliers.Queries.GetSupplier;
using POS.Domain.Inventory;
using POS.Domain.Purchasing;
using POS.UnitTests.Support;

namespace POS.UnitTests.Purchasing;

public class PurchaseReturnTests : IAsyncLifetime
{
    private TestApp _app = null!;
    private int _productId;
    private int _supplierId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _productId = (await _app.Sender.Send(new CreateProductCommand { Name = "زيت", Sku = "OIL", CategoryId = 1, UnitId = 1, PurchaseCost = 50, SellingPrice = 70 })).Value;
        await _app.Sender.Send(new PostStockMovementCommand { ProductId = _productId, WarehouseId = 1, Type = StockMovementType.OpeningBalance, Quantity = 10 });
        _supplierId = (await _app.Sender.Send(new CreateSupplierCommand { Name = "مورد" })).Value;
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private ReturnPurchaseCommand Command(decimal qty) => new()
    {
        SupplierId = _supplierId, WarehouseId = 1, Lines = [new ReturnPurchaseLineRequest(_productId, qty, 50)], Reason = "تالف",
    };

    [Fact]
    public async Task A_purchase_return_takes_stock_out_and_lowers_the_supplier_balance()
    {
        var result = await _app.Sender.Send(Command(4));
        var supplier = (await _app.Sender.Send(new GetSupplierQuery(_supplierId))).Value!;
        await using var db = _app.NewContext();
        var stock = await db.StockBalances.Where(b => b.ProductId == _productId).Select(b => b.Quantity).FirstAsync();

        Assert.True(result.IsSuccess);
        Assert.Equal(6, stock);
        Assert.Equal(-200, supplier.Payable);
    }

    [Fact]
    public async Task You_cannot_return_more_than_is_in_stock()
    {
        var result = await _app.Sender.Send(Command(11));

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task A_return_needs_at_least_one_line()
    {
        var result = await _app.Sender.Send(new ReturnPurchaseCommand { SupplierId = _supplierId, WarehouseId = 1 });

        Assert.Contains(PurchasingErrors.ReturnLinesRequired, result.Errors);
    }
}
