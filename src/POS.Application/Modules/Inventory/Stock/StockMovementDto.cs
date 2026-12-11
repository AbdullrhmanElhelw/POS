using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Stock;

public sealed record StockMovementDto(
    long Id,
    DateTime OccurredAtUtc,
    int ProductId,
    string ProductName,
    string Sku,
    int WarehouseId,
    string WarehouseName,
    StockMovementType Type,
    decimal QuantityChange,
    decimal BalanceAfter,
    string? Reference,
    string? Note);
