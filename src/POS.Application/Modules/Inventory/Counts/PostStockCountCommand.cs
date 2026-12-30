using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Inventory.Counts;

/// <summary>Turns the differences of a count into stock adjustments and locks the count.</summary>
public sealed record PostStockCountCommand(int CountId) : ICommand, IRequirePermission
{
    public string Permission => Permissions.InventoryCountsManage;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.InventoryAdjust];
}
