namespace POS.Domain.Purchasing;

public sealed record PurchaseReturnLine(int ProductId, decimal Quantity, decimal UnitCost);
