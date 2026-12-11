namespace POS.Web.Models;

/// <summary>One product line while an order is being composed in the browser.</summary>
public sealed class PurchaseLineModel
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }

    public decimal LineTotal => Quantity * UnitCost;
}
