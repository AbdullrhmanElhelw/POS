namespace POS.Domain.Purchasing;

public sealed record GoodsReceiptLine(int ProductId, decimal Quantity, decimal UnitCost);
