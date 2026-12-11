using POS.Domain.Purchasing;

namespace POS.Infrastructure.Purchasing;

/// <summary>Query shape that can be filtered in SQL before it is mapped to a DTO.</summary>
internal sealed class OrderRow
{
    public int Id { get; init; }
    public string Number { get; init; } = string.Empty;
    public int SupplierId { get; init; }
    public string SupplierName { get; init; } = string.Empty;
    public int WarehouseId { get; init; }
    public string WarehouseName { get; init; } = string.Empty;
    public PurchaseOrderStatus Status { get; init; }
    public decimal Total { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public string? Notes { get; init; }
}
