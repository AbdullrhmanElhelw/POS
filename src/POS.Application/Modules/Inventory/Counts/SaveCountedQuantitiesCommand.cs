using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Inventory.Counts;

/// <summary>Stores the counted quantities typed so far. A null quantity means "not counted yet".</summary>
public sealed record SaveCountedQuantitiesCommand(int CountId, IReadOnlyDictionary<int, decimal?> Counted)
    : ICommand, IRequirePermission
{
    public string Permission => Permissions.InventoryCountsManage;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.InventoryAdjust];
}
