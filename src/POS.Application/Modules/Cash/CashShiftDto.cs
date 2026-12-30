using POS.Domain.Cash;

namespace POS.Application.Modules.Cash;

public sealed record CashShiftDto(
    int Id,
    int RegisterId,
    string RegisterName,
    string CashierName,
    DateTime OpenedAtUtc,
    decimal OpeningAmount,
    CashShiftStatus Status,
    DateTime? ClosedAtUtc,
    decimal ExpectedAmount,
    decimal? CountedAmount,
    DateTime? ReviewedAtUtc,
    IReadOnlyList<CashMovementDto> Movements,
    DateOnly? BusinessDate = null)
{
    /// <summary>Counted minus expected; null until the shift is closed.</summary>
    public decimal? Difference => CountedAmount - ExpectedAmount;
}
