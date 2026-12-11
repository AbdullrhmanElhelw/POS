using POS.Application.Common.Messaging;
using POS.Domain.Identity;
using POS.Domain.Sales;

namespace POS.Application.Modules.Sales.Sales.Commands.ReturnSale;

public sealed record ReturnSaleCommand : ICommand<int>, IRequirePermission
{
    public int SaleId { get; init; }
    public IReadOnlyList<ReturnLineRequest> Lines { get; init; } = [];
    public RefundMethod Method { get; init; } = RefundMethod.Cash;
    public string? Reason { get; init; }

    string IRequirePermission.Permission => Permissions.SalesReturn;
}
