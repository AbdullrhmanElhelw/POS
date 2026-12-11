using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Purchasing.Orders.Commands.CreatePurchaseOrder;

public sealed record CreatePurchaseOrderCommand : ICommand<int>, IRequirePermission
{
    public int SupplierId { get; init; }
    public int WarehouseId { get; init; }
    public string? Notes { get; init; }
    public IReadOnlyList<PurchaseOrderLineInput> Lines { get; init; } = [];

    string IRequirePermission.Permission => Permissions.PurchasesCreate;
}
