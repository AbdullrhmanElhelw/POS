namespace POS.Application.Modules.Inventory.Warehouses;

public sealed record WarehouseDto(int Id, string Name, string Code, bool IsActive);
