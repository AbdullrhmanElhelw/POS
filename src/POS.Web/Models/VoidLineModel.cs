namespace POS.Web.Models;

/// <summary>UI model for a single line in the partial-void form on a sale detail page.</summary>
public sealed class VoidLineModel
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public decimal Remaining { get; init; }
    public decimal Quantity { get; set; }
}
