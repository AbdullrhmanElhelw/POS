namespace POS.Domain.Inventory;

/// <summary>Why stock changed. The numeric values are stored in the database, so never renumber them.</summary>
public enum StockMovementType
{
    OpeningBalance = 1,
    PurchaseReceipt = 2,
    SalesIssue = 3,
    SalesReturn = 4,
    PurchaseReturn = 5,
    TransferOut = 6,
    TransferIn = 7,
    PositiveAdjustment = 8,
    NegativeAdjustment = 9,
}
