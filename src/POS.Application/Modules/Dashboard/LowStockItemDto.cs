namespace POS.Application.Modules.Dashboard;

public sealed record LowStockItemDto(int ProductId, string Name, string Sku, string Warehouse, decimal Quantity, decimal Minimum);
