using POS.Application.Common.Messaging;
using POS.Domain.Identity;
using POS.Domain.Sales;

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
    public OrderType OrderType { get; init; } = OrderType.Takeaway;
    public int? TableId { get; init; }
    public string? TableName { get; init; }
    public int? DeliveryZoneId { get; init; }
    public string? DeliveryZoneName { get; init; }
    public decimal DeliveryFee { get; init; }
    public string? DeliveryAddress { get; init; }

    /// <summary>Optional key that makes a repeated submit return the first sale (BR-014).</summary>
    public Guid? SubmissionId { get; init; }

    string IRequirePermission.Permission => Permissions.SalesCreate;
}
