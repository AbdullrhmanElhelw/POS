namespace POS.Domain.Inventory;

public static class StockMovementTypeExtensions
{
    /// <summary>True when the movement adds stock, false when it removes stock.</summary>
    public static bool IncreasesStock(this StockMovementType type) => type switch
    {
        StockMovementType.OpeningBalance => true,
        StockMovementType.PurchaseReceipt => true,
        StockMovementType.SalesReturn => true,
        StockMovementType.TransferIn => true,
        StockMovementType.PositiveAdjustment => true,
        _ => false,
    };
}
