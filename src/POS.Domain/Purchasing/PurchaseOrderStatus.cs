namespace POS.Domain.Purchasing;

/// <summary>Numeric values are stored in the database, so never renumber them.</summary>
public enum PurchaseOrderStatus
{
    Draft = 1,
    Approved = 2,
    PartiallyReceived = 3,
    Received = 4,
    Cancelled = 5,
}
