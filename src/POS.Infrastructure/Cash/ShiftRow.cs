using POS.Domain.Cash;

namespace POS.Infrastructure.Cash;

/// <summary>Query shape that can be filtered in SQL before it is mapped to a DTO.</summary>
internal sealed class ShiftRow
{
    public int Id { get; init; }
    public int RegisterId { get; init; }
    public string RegisterName { get; init; } = string.Empty;
    public string CashierName { get; init; } = string.Empty;
    public DateTime OpenedAtUtc { get; init; }
    public decimal OpeningAmount { get; init; }
    public CashShiftStatus Status { get; init; }
    public DateTime? ClosedAtUtc { get; init; }
    public decimal ExpectedAmount { get; init; }
    public decimal? CountedAmount { get; init; }
    public DateTime? ReviewedAtUtc { get; init; }
    public DateOnly? BusinessDate { get; init; }
}
