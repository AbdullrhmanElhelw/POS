using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Inventory.Warehouses.Commands.UpdateWarehouse;

public sealed record UpdateWarehouseCommand : ICommand, IWarehouseFields, IRequirePermission
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;

    int? IWarehouseFields.ExcludedWarehouseId => Id;

    string IRequirePermission.Permission => Permissions.InventoryManageWarehouses;
}
