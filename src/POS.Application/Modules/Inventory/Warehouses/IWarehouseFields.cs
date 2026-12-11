namespace POS.Application.Modules.Inventory.Warehouses;

public interface IWarehouseFields
{
    int? ExcludedWarehouseId { get; }

    string Name { get; }

    string Code { get; }
}
