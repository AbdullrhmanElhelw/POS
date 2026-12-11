using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.ReturnPurchase;

public sealed record ReturnPurchaseCommand : ICommand<int>, IRequirePermission
{
    public int SupplierId { get; init; }
    public int WarehouseId { get; init; }
    public IReadOnlyList<ReturnPurchaseLineRequest> Lines { get; init; } = [];
    public string? Reason { get; init; }

    string IRequirePermission.Permission => Permissions.PurchasesReturn;
}
