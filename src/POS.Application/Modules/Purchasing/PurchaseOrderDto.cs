using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing;

public sealed record PurchaseOrderDto(
    int Id,
    string Number,
    int SupplierId,
    string SupplierName,
    int WarehouseId,
    string WarehouseName,
    PurchaseOrderStatus Status,
    decimal Total,
    DateTime CreatedAtUtc,
    string? Notes,
    IReadOnlyList<PurchaseOrderItemDto> Items);
