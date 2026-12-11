using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Counts;

public sealed record StockCountDto(
    int Id,
    string Reference,
    int WarehouseId,
    string WarehouseName,
    string? Note,
    StockCountStatus Status,
    DateTime CreatedAtUtc,
    DateTime? PostedAtUtc,
    int LineCount,
    int CountedCount);
