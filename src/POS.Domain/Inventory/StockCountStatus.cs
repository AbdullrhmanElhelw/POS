namespace POS.Domain.Inventory;

/// <summary>The numeric values are stored in the database, so never renumber them.</summary>
public enum StockCountStatus
{
    Draft = 1,
    Posted = 2,
}
