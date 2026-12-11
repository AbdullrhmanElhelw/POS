using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Purchasing.Orders.Commands.CancelPurchaseOrder;

public sealed record CancelPurchaseOrderCommand(int OrderId) : ICommand, IRequirePermission
{
    public string Permission => Permissions.PurchasesCreate;
}
