using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Inventory.Warehouses.Commands.CreateWarehouse;

public sealed record CreateWarehouseCommand : ICommand<int>, IWarehouseFields, IRequirePermission
{
    public string Name { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;

    int? IWarehouseFields.ExcludedWarehouseId => null;

    string IRequirePermission.Permission => Permissions.InventoryManageWarehouses;
}
