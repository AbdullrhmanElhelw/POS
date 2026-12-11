using Microsoft.EntityFrameworkCore;
using POS.Application.Common.Abstractions;
using POS.Application.Common.Results;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Inventory;
using POS.Application.Modules.Inventory.Stock;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Application.Modules.Inventory.Stock.Commands.TransferStock;
using POS.Application.Modules.Inventory.Stock.Queries.SearchStockBalances;
using POS.Application.Modules.Inventory.Stock.Queries.SearchStockMovements;
using POS.Application.Modules.Inventory.Warehouses.Commands.CreateWarehouse;
using POS.Application.Modules.Inventory.Warehouses.Commands.SetWarehouseActive;
using POS.Domain.Identity;
using POS.Domain.Inventory;
using POS.UnitTests.Support;

namespace POS.UnitTests.Inventory;

public class StockCommandTests : IAsyncLifetime
{
    private const int Main = 1;
    private const int Branch = 2;

    private TestApp _app = null!;
    private int _productId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _productId = (await _app.Sender.Send(new CreateProductCommand
        {
            Name = "لبن", Sku = "MILK", CategoryId = 1, UnitId = 1, MinimumStock = 5,
        })).Value;
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private Task<Result> Post(StockMovementType type, decimal quantity, int warehouse = Main) =>
        _app.Sender.Send(new PostStockMovementCommand { ProductId = _productId, WarehouseId = warehouse, Type = type, Quantity = quantity });

    private async Task<decimal> QuantityAt(int warehouse)
    {
        await using var db = _app.NewContext();
        return await db.StockBalances.Where(b => b.WarehouseId == warehouse).Select(b => b.Quantity).FirstOrDefaultAsync();
    }

    [Fact]
    public async Task Posting_a_receipt_updates_the_balance_and_writes_one_ledger_row()
    {
        var result = await Post(StockMovementType.PurchaseReceipt, 10);

        Assert.True(result.IsSuccess);
        Assert.Equal(10, await QuantityAt(Main));
        var movements = (await _app.Sender.Send(new SearchStockMovementsQuery())).Value!;
        var row = Assert.Single(movements.Items);
        Assert.Equal(10, row.BalanceAfter);
        Assert.Equal("لبن", row.ProductName);
    }

    [Fact]
    public async Task Issuing_more_than_available_fails_and_changes_nothing()
    {
        await Post(StockMovementType.OpeningBalance, 3);

        var result = await Post(StockMovementType.NegativeAdjustment, 4);

        Assert.Contains(InventoryErrors.InsufficientStock, result.Errors);
        Assert.Equal(3, await QuantityAt(Main));
        Assert.Equal(1, (await _app.Sender.Send(new SearchStockMovementsQuery())).Value!.TotalCount);
    }

    [Fact]
    public async Task Negative_stock_works_when_the_setting_allows_it()
    {
        _app.Settings.AllowNegativeStock = true;

        var result = await Post(StockMovementType.NegativeAdjustment, 2);

        Assert.True(result.IsSuccess);
        Assert.Equal(-2, await QuantityAt(Main));
    }

    [Fact]
    public async Task Sales_and_transfer_movement_types_cannot_be_posted_by_hand()
    {
        var result = await Post(StockMovementType.SalesIssue, 1);

        Assert.Contains(InventoryErrors.MovementTypeNotAllowed, result.Errors);
    }

    [Fact]
    public async Task Unknown_product_and_warehouse_and_bad_quantity_are_rejected()
    {
        var result = await _app.Sender.Send(new PostStockMovementCommand { ProductId = 999, WarehouseId = 999, Quantity = 0 });

        Assert.Contains(InventoryErrors.ProductNotFound, result.Errors);
        Assert.Contains(InventoryErrors.WarehouseNotFound, result.Errors);
        Assert.Contains(InventoryErrors.QuantityInvalid, result.Errors);
    }

    [Fact]
    public async Task Inactive_warehouse_cannot_receive_stock()
    {
        await _app.Sender.Send(new SetWarehouseActiveCommand(Branch, false));

        var result = await Post(StockMovementType.PurchaseReceipt, 1, Branch);

        Assert.Contains(InventoryErrors.WarehouseInactive, result.Errors);
    }

    [Fact]
    public async Task Transfer_moves_stock_and_writes_two_linked_ledger_rows()
    {
        await Post(StockMovementType.OpeningBalance, 10);

        var result = await _app.Sender.Send(new TransferStockCommand { ProductId = _productId, FromWarehouseId = Main, ToWarehouseId = Branch, Quantity = 4 });

        Assert.True(result.IsSuccess);
        Assert.Equal(6, await QuantityAt(Main));
        Assert.Equal(4, await QuantityAt(Branch));
        var rows = (await _app.Sender.Send(new SearchStockMovementsQuery { Type = null })).Value!.Items
            .Where(m => m.Type is StockMovementType.TransferOut or StockMovementType.TransferIn).ToList();
        Assert.Equal(2, rows.Count);
        Assert.Single(rows.Select(r => r.Reference).Distinct());
    }

    [Fact]
    public async Task Transfer_with_not_enough_stock_changes_neither_warehouse()
    {
        await Post(StockMovementType.OpeningBalance, 2);

        var result = await _app.Sender.Send(new TransferStockCommand { ProductId = _productId, FromWarehouseId = Main, ToWarehouseId = Branch, Quantity = 5 });

        Assert.Contains(InventoryErrors.InsufficientStock, result.Errors);
        Assert.Equal(2, await QuantityAt(Main));
        Assert.Equal(0, await QuantityAt(Branch));
    }

    [Fact]
    public async Task Transfer_to_the_same_warehouse_is_rejected()
    {
        var result = await _app.Sender.Send(new TransferStockCommand { ProductId = _productId, FromWarehouseId = Main, ToWarehouseId = Main, Quantity = 1 });

        Assert.Contains(InventoryErrors.TransferSameWarehouse, result.Errors);
    }

    [Fact]
    public async Task Ledger_rows_always_add_up_to_the_balance()
    {
        await Post(StockMovementType.OpeningBalance, 20);
        await Post(StockMovementType.PurchaseReceipt, 5);
        await Post(StockMovementType.NegativeAdjustment, 7);
        await Post(StockMovementType.PurchaseReturn, 3);

        await using var db = _app.NewContext();
        var ledgerTotal = (await db.StockMovements.Where(m => m.WarehouseId == Main).Select(m => m.QuantityChange).ToListAsync()).Sum();
        Assert.Equal(15, ledgerTotal);
        Assert.Equal(ledgerTotal, await QuantityAt(Main));
    }

    [Fact]
    public async Task Low_stock_filter_returns_only_products_at_or_below_their_minimum()
    {
        await Post(StockMovementType.OpeningBalance, 5);

        var low = (await _app.Sender.Send(new SearchStockBalancesQuery { LowStockOnly = true })).Value!;
        await Post(StockMovementType.PurchaseReceipt, 10);
        var afterReceipt = (await _app.Sender.Send(new SearchStockBalancesQuery { LowStockOnly = true })).Value!;

        Assert.Single(low.Items);
        Assert.True(low.Items[0].IsLow);
        Assert.Empty(afterReceipt.Items);
    }

    [Fact]
    public async Task Everything_checks_inventory_permissions()
    {
        _app.User.Permissions = [Permissions.ProductsView];

        Assert.Contains(CommonErrors.Forbidden, (await Post(StockMovementType.PurchaseReceipt, 1)).Errors);
        Assert.Contains(CommonErrors.Forbidden, (await _app.Sender.Send(new TransferStockCommand { ProductId = _productId, FromWarehouseId = Main, ToWarehouseId = Branch, Quantity = 1 })).Errors);
        Assert.Contains(CommonErrors.Forbidden, (await _app.Sender.Send(new CreateWarehouseCommand { Name = "x", Code = "x" })).Errors);
        Assert.Contains(CommonErrors.Forbidden, (await _app.Sender.Send(new SearchStockBalancesQuery())).Errors);
        Assert.Contains(CommonErrors.Forbidden, (await _app.Sender.Send(new SearchStockMovementsQuery())).Errors);
    }

    [Fact]
    public async Task Warehouse_code_must_be_unique_ignoring_case()
    {
        var duplicate = await _app.Sender.Send(new CreateWarehouseCommand { Name = "جديد", Code = "Main" });
        var created = await _app.Sender.Send(new CreateWarehouseCommand { Name = "جديد", Code = "new" });

        Assert.Contains(InventoryErrors.WarehouseCodeDuplicate, duplicate.Errors);
        Assert.True(created.IsSuccess);
    }

    [Fact]
    public async Task A_ledger_row_cannot_be_edited_or_deleted()
    {
        await Post(StockMovementType.OpeningBalance, 1);
        await using var db = _app.NewContext();
        var movement = await db.StockMovements.FirstAsync();

        db.StockMovements.Remove(movement);

        await Assert.ThrowsAsync<InvalidOperationException>(() => ((IUnitOfWork)db).SaveChangesAsync());
    }

    [Fact]
    public async Task Two_simultaneous_updates_of_one_balance_cannot_both_win()
    {
        await Post(StockMovementType.OpeningBalance, 10);
        await using var first = _app.NewContext();
        await using var second = _app.NewContext();
        var a = await first.StockBalances.FirstAsync();
        var b = await second.StockBalances.FirstAsync();

        a.Apply(StockMovementType.PurchaseReceipt, 1, false, null, null, null);
        b.Apply(StockMovementType.PurchaseReceipt, 1, false, null, null, null);
        await ((IUnitOfWork)first).SaveChangesAsync();

        await Assert.ThrowsAsync<ConcurrencyConflictException>(() => ((IUnitOfWork)second).SaveChangesAsync());
    }

    [Fact]
    public async Task A_conflict_is_retried_on_fresh_data_so_no_update_is_lost()
    {
        await Post(StockMovementType.OpeningBalance, 10);
        var interfered = false;

        var result = await ConcurrencyRetry.RunAsync(
            (IUnitOfWork)_app.Db,
            async () =>
            {
                var balance = await _app.Db.StockBalances.FirstAsync();
                if (!interfered)
                {
                    interfered = true;
                    await using var other = _app.NewContext();
                    var theirs = await other.StockBalances.FirstAsync();
                    theirs.Apply(StockMovementType.PurchaseReceipt, 5, false, null, null, null);
                    await ((IUnitOfWork)other).SaveChangesAsync();
                }

                var movement = balance.Apply(StockMovementType.PurchaseReceipt, 1, false, null, null, null);
                _app.Db.StockMovements.Add(movement);
            },
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(16, await QuantityAt(Main));
    }
}
