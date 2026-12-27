using POS.Domain.Sales;

namespace POS.Application.Modules.Sales;

public sealed record SaleListItemDto(
    int Id, string Number, DateTime CreatedAtUtc, string CashierName, string? CustomerName, decimal Total, decimal CreditAmount, decimal ReturnedTotal, bool IsVoided = false,
    int ReceiptSequence = 0, OrderType OrderType = OrderType.Takeaway, string? TableName = null, string? DriverName = null)
{
    public SaleStatus Status => IsVoided ? SaleStatus.Cancelled : ReturnedTotal <= 0
        ? SaleStatus.Completed
        : ReturnedTotal >= Total ? SaleStatus.Returned : SaleStatus.PartiallyReturned;
}
