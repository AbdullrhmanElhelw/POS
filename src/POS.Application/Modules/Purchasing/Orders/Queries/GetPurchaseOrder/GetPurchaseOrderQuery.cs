using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Purchasing.Orders.Queries.GetPurchaseOrder;

public sealed record GetPurchaseOrderQuery(int OrderId) : IQuery<PurchaseOrderDto>, IRequirePermission
{
    public string Permission => Permissions.PurchasesView;
}
