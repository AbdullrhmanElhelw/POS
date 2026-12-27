namespace POS.Infrastructure.Sales;

/// <summary>Query shape that can be filtered in SQL before it is mapped to a DTO.</summary>
internal sealed class SaleRow
{
    public int Id { get; init; }
    public string Number { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public string CashierName { get; init; } = string.Empty;
    public int? CustomerId { get; init; }
    public string? CustomerName { get; init; }
    public decimal Total { get; init; }
    public decimal CreditAmount { get; init; }
    public decimal ReturnedTotal { get; init; }
    public bool IsVoided { get; init; }
    public int ReceiptSequence { get; init; }
    public POS.Domain.Sales.OrderType OrderType { get; init; }
    public string? TableName { get; init; }
    public string? DriverName { get; init; }
}
