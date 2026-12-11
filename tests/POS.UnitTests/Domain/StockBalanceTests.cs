using POS.Domain.Common;
using POS.Domain.Inventory;

namespace POS.UnitTests.Domain;

public class StockBalanceTests
{
    private static StockBalance Balance(decimal opening = 0)
    {
        var balance = StockBalance.Open(productId: 1, warehouseId: 1);
        if (opening > 0)
        {
            balance.Apply(StockMovementType.OpeningBalance, opening, false, null, null, null);
        }

        return balance;
    }

    [Fact]
    public void Receipt_increases_the_balance_and_returns_a_matching_ledger_row()
    {
        var balance = Balance(10);

        var movement = balance.Apply(StockMovementType.PurchaseReceipt, 5, false, " PO-1 ", null, Guid.Empty);

        Assert.Equal(15, balance.Quantity);
        Assert.Equal(5, movement.QuantityChange);
        Assert.Equal(15, movement.BalanceAfter);
        Assert.Equal("PO-1", movement.Reference);
    }

    [Fact]
    public void Issue_decreases_the_balance_with_a_negative_ledger_row()
    {
        var balance = Balance(10);

        var movement = balance.Apply(StockMovementType.SalesIssue, 4, false, null, null, null);

        Assert.Equal(6, balance.Quantity);
        Assert.Equal(-4, movement.QuantityChange);
    }

    [Fact]
    public void Stock_cannot_go_below_zero_by_default_and_the_balance_stays_unchanged()
    {
        var balance = Balance(3);

        var exception = Assert.Throws<DomainException>(() => balance.Apply(StockMovementType.SalesIssue, 4, false, null, null, null));

        Assert.Equal(InventoryErrors.InsufficientStock, exception.ErrorCode);
        Assert.Equal(3, balance.Quantity);
    }

    [Fact]
    public void Negative_stock_is_allowed_only_when_the_setting_allows_it()
    {
        var balance = Balance(3);

        var movement = balance.Apply(StockMovementType.SalesIssue, 4, allowNegativeStock: true, null, null, null);

        Assert.Equal(-1, balance.Quantity);
        Assert.Equal(-1, movement.BalanceAfter);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Quantity_must_be_positive(decimal quantity)
    {
        var exception = Assert.Throws<DomainException>(() => Balance().Apply(StockMovementType.PurchaseReceipt, quantity, false, null, null, null));

        Assert.Equal(InventoryErrors.QuantityInvalid, exception.ErrorCode);
    }

    [Fact]
    public void Every_change_moves_the_version_forward()
    {
        var balance = Balance();

        balance.Apply(StockMovementType.PurchaseReceipt, 1, false, null, null, null);
        balance.Apply(StockMovementType.PurchaseReceipt, 1, false, null, null, null);

        Assert.Equal(2, balance.Version);
    }

    [Theory]
    [InlineData(StockMovementType.OpeningBalance, true)]
    [InlineData(StockMovementType.PurchaseReceipt, true)]
    [InlineData(StockMovementType.SalesReturn, true)]
    [InlineData(StockMovementType.TransferIn, true)]
    [InlineData(StockMovementType.PositiveAdjustment, true)]
    [InlineData(StockMovementType.SalesIssue, false)]
    [InlineData(StockMovementType.PurchaseReturn, false)]
    [InlineData(StockMovementType.TransferOut, false)]
    [InlineData(StockMovementType.NegativeAdjustment, false)]
    public void Each_movement_type_knows_its_direction(StockMovementType type, bool increases) =>
        Assert.Equal(increases, type.IncreasesStock());

    [Fact]
    public void Warehouse_code_is_normalized_to_upper_case()
    {
        var warehouse = Warehouse.Create("  الرئيسي ", " main ");

        Assert.Equal("MAIN", warehouse.Code);
        Assert.Equal("الرئيسي", warehouse.Name);
    }
}
