using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Purchasing.Orders.Commands.ReceivePurchaseOrder;

/// <summary>Records one delivery (possibly partial), raises stock in the order's warehouse and adds to what is owed to the supplier.</summary>
public sealed record ReceivePurchaseOrderCommand : ICommand, IRequirePermission
{
    public int OrderId { get; init; }
    public string? SupplierInvoiceNumber { get; init; }
    public IReadOnlyList<ReceivedLineInput> Lines { get; init; } = [];

    string IRequirePermission.Permission => Permissions.PurchasesReceive;
}
