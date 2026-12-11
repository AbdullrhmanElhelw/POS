namespace POS.Application.Modules.Inventory.Warehouses.Commands.CreateWarehouse;

public sealed class CreateWarehouseCommandValidator(IInventoryRepository repository)
    : WarehouseCommandValidator<CreateWarehouseCommand>(repository);
