using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Inventory.Counts;

/// <summary>Starts a count of one warehouse, pre-filled with every product the system holds there.</summary>
public sealed record StartStockCountCommand(int WarehouseId, string? Note) : ICommand<int>, IRequirePermission
{
    public string Permission => Permissions.InventoryCountsManage;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.InventoryAdjust];
}
