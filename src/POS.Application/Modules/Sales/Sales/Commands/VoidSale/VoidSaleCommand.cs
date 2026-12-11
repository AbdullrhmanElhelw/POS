using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Sales.Sales.Commands.VoidSale;

/// <summary>Cancels a whole invoice that has no returns: goods go back on the shelf and the money is reversed.</summary>
public sealed record VoidSaleCommand(int SaleId, string? Reason) : ICommand, IRequirePermission
{
    string IRequirePermission.Permission => Permissions.SalesCancel;
}
