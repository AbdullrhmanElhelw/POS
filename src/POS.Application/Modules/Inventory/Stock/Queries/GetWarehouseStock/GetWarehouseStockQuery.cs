using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Inventory.Stock.Queries.GetWarehouseStock;

/// <summary>The quantity on hand of some products in one warehouse (what the POS shows on its product cards).</summary>
public sealed record GetWarehouseStockQuery(int WarehouseId, IReadOnlyCollection<int> ProductIds)
    : IQuery<IReadOnlyDictionary<int, decimal>>, IRequirePermission
{
    string IRequirePermission.Permission => Permissions.SalesCreate;
}
