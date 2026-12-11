namespace POS.Application.Modules.Inventory.Stock;

public sealed record StockBalanceDto(
    int ProductId,
    string ProductName,
    string Sku,
    string UnitSymbol,
    int WarehouseId,
    string WarehouseName,
    decimal Quantity,
    decimal MinimumStock)
{
    public bool IsLow => Quantity <= MinimumStock;
}
