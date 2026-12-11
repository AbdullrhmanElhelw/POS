namespace POS.Domain.Purchasing;

/// <summary>A requested product line when creating an order.</summary>
public sealed record PurchaseLine(int ProductId, decimal Quantity, decimal UnitCost);
