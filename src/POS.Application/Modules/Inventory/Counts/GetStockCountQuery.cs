using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Inventory.Counts;

public sealed record GetStockCountQuery(int Id) : IQuery<StockCountDetailDto>, IRequirePermission
{
    public string Permission => Permissions.InventoryCountsView;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.InventoryCountsManage, Permissions.InventoryView];
}
