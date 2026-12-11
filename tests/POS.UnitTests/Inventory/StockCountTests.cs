using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Inventory.Counts;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Domain.Inventory;
using POS.UnitTests.Support;

namespace POS.UnitTests.Inventory;

public class StockCountTests : IAsyncLifetime
{
    private const int Main = 1;

    private TestApp _app = null!;
    private int _productId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _productId = (await _app.Sender.Send(new CreateProductCommand { Name = "لبن", Sku = "MILK", CategoryId = 1, UnitId = 1 })).Value;
        await _app.Sender.Send(new PostStockMovementCommand { ProductId = _productId, WarehouseId = Main, Type = StockMovementType.OpeningBalance, Quantity = 10 });
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private async Task<decimal> BalanceAsync()
    {
        await using var db = _app.NewContext();
        return await db.StockBalances.Where(b => b.WarehouseId == Main).Select(b => b.Quantity).FirstAsync();
    }

    [Fact]
    public async Task Post_adjusts_stock_to_the_counted_quantity()
    {
        var id = (await _app.Sender.Send(new StartStockCountCommand(Main, null))).Value;
        await _app.Sender.Send(new SaveCountedQuantitiesCommand(id, new Dictionary<int, decimal?> { [_productId] = 7 }));

        var result = await _app.Sender.Send(new PostStockCountCommand(id));

        Assert.True(result.IsSuccess);
        Assert.Equal(7, await BalanceAsync());
    }

    [Fact]
    public async Task Post_is_rejected_when_nothing_was_counted()
    {
        var id = (await _app.Sender.Send(new StartStockCountCommand(Main, null))).Value;

        var result = await _app.Sender.Send(new PostStockCountCommand(id));

        Assert.Contains(InventoryErrors.CountNothingCounted, result.Errors);
        Assert.Equal(10, await BalanceAsync());
    }

    [Fact]
    public async Task A_count_cannot_be_posted_twice()
    {
        var id = (await _app.Sender.Send(new StartStockCountCommand(Main, null))).Value;
        await _app.Sender.Send(new SaveCountedQuantitiesCommand(id, new Dictionary<int, decimal?> { [_productId] = 12 }));
        await _app.Sender.Send(new PostStockCountCommand(id));

        var again = await _app.Sender.Send(new PostStockCountCommand(id));

        Assert.Contains(InventoryErrors.CountAlreadyPosted, again.Errors);
        Assert.Equal(12, await BalanceAsync());
    }

    [Fact]
    public async Task Posted_difference_tracks_the_live_balance_at_posting_time()
    {
        var id = (await _app.Sender.Send(new StartStockCountCommand(Main, null))).Value;
        await _app.Sender.Send(new SaveCountedQuantitiesCommand(id, new Dictionary<int, decimal?> { [_productId] = 7 }));
        await _app.Sender.Send(new PostStockMovementCommand { ProductId = _productId, WarehouseId = Main, Type = StockMovementType.PositiveAdjustment, Quantity = 2 });

        var posted = await _app.Sender.Send(new PostStockCountCommand(id));
        var detail = await _app.Sender.Send(new GetStockCountQuery(id));

        Assert.True(posted.IsSuccess);
        Assert.Equal(7, await BalanceAsync());
        Assert.Equal(-5, Assert.Single(detail.Value!.Lines).PostedDifference);
    }

}
