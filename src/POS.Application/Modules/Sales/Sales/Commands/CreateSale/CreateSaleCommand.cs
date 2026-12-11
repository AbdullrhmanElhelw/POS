using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Sales.Sales.Commands.CreateSale;

public sealed record CreateSaleCommand : ICommand<int>, IRequirePermission
{
    public int WarehouseId { get; init; }
    public int? CustomerId { get; init; }
    public IReadOnlyList<SaleLineRequest> Lines { get; init; } = [];
    public decimal InvoiceDiscount { get; init; }
    public decimal CashTendered { get; init; }
    public decimal CardAmount { get; init; }
    public decimal CreditAmount { get; init; }

    /// <summary>Optional key that makes a repeated submit return the first sale (BR-014).</summary>
    public Guid? SubmissionId { get; init; }

    string IRequirePermission.Permission => Permissions.SalesCreate;
}
