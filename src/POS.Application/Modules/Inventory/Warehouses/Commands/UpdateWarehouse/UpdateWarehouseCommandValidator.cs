namespace POS.Application.Modules.Inventory.Warehouses.Commands.UpdateWarehouse;

public sealed class UpdateWarehouseCommandValidator(IInventoryRepository repository)
    : WarehouseCommandValidator<UpdateWarehouseCommand>(repository);
