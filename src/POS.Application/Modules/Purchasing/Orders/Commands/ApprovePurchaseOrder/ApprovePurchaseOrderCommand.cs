using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Purchasing.Orders.Commands.ApprovePurchaseOrder;

public sealed record ApprovePurchaseOrderCommand(int OrderId) : ICommand, IRequirePermission
{
    public string Permission => Permissions.PurchasesApprove;
}
