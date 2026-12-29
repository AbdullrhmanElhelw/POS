using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Sales.Sales.Commands.VoidSaleItems;

/// <summary>Voids specific item quantities on an active invoice without cancelling the whole sale.</summary>
public sealed record VoidSaleItemsCommand : ICommand, IRequirePermission
{
    public int SaleId { get; init; }
    public IReadOnlyList<VoidSaleItemRequest> Lines { get; init; } = [];
    public string? Reason { get; init; }

    string IRequirePermission.Permission => Permissions.SalesCancel;
}
