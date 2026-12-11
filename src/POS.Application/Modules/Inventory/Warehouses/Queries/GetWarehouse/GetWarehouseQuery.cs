using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Inventory.Warehouses.Queries.GetWarehouse;

public sealed record GetWarehouseQuery(int WarehouseId) : IQuery<WarehouseDto>, IRequirePermission
{
    public string Permission => Permissions.InventoryView;
}
