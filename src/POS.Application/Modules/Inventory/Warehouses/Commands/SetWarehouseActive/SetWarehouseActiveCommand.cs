using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Inventory.Warehouses.Commands.SetWarehouseActive;

public sealed record SetWarehouseActiveCommand(int WarehouseId, bool IsActive) : ICommand, IRequirePermission
{
    public string Permission => Permissions.InventoryManageWarehouses;
}
