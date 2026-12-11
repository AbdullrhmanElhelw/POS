namespace POS.Web.Models;

public sealed class ReturnLineModel
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public decimal Remaining { get; init; }
    public decimal Quantity { get; set; }
    public bool Restock { get; set; } = true;
}
