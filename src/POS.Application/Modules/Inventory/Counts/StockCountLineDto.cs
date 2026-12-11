namespace POS.Application.Modules.Inventory.Counts;

public sealed record StockCountLineDto(
    int ProductId,
    string ProductName,
    string Sku,
    decimal SystemQuantity,
    decimal? CountedQuantity,
    decimal? PostedDifference);
