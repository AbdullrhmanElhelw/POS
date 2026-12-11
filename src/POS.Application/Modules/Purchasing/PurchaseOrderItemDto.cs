namespace POS.Application.Modules.Purchasing;

public sealed record PurchaseOrderItemDto(
    int ProductId,
    string ProductName,
    string Sku,
    string UnitSymbol,
    decimal OrderedQuantity,
    decimal ReceivedQuantity,
    decimal UnitCost)
{
    public decimal RemainingQuantity => OrderedQuantity - ReceivedQuantity;

    public decimal LineTotal => OrderedQuantity * UnitCost;
}
