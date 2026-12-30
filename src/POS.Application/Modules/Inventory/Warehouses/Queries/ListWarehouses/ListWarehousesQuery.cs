using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Inventory.Warehouses.Queries.ListWarehouses;

public sealed record ListWarehousesQuery(bool IncludeInactive = true) : IQuery<IReadOnlyList<WarehouseDto>>, IRequirePermission
{
    public string Permission => Permissions.InventoryView;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.InventoryCountsView, Permissions.InventoryCountsManage];
}
