namespace POS.Web.Models;

/// <summary>The quantity arriving for one ordered product in a delivery.</summary>
public sealed class ReceiveLineModel
{
    public int ProductId { get; init; }
    public decimal Remaining { get; init; }
    public decimal Quantity { get; set; }
}
