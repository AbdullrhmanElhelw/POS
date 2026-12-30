using POS.Domain.Common;

namespace POS.Domain.Cash;

/// <summary>
/// A cashier's shift on one register: opening cash, the cash movements during the shift, and the count at closing.
/// A closed shift accepts nothing new and is kept for audit.
/// </summary>
public sealed class CashShift : Entity
{
    public const int NameMaxLength = 100;

    private readonly List<CashMovement> _movements = [];

    private CashShift()
    {
    }

    public int RegisterId { get; private set; }

    public Guid CashierUserId { get; private set; }

    public string CashierName { get; private set; } = string.Empty;

    public decimal OpeningAmount { get; private set; }

    /// <summary>Business date when opened under DailyClose work mode.</summary>
    public DateOnly? BusinessDate { get; private set; }

    public CashShiftStatus Status { get; private set; } = CashShiftStatus.Open;

    public DateTime? ClosedAtUtc { get; private set; }

    public decimal? CountedAmount { get; private set; }

    public Guid? ReviewedByUserId { get; private set; }

    public DateTime? ReviewedAtUtc { get; private set; }

    /// <summary>Concurrency token: two people cannot change the same shift at once without one of them retrying.</summary>
    public long Version { get; private set; }

    public IReadOnlyList<CashMovement> Movements => _movements;

    /// <summary>Opening cash plus every movement: what the drawer should hold.</summary>
    public decimal ExpectedAmount => OpeningAmount + _movements.Sum(m => m.Amount);

    /// <summary>Counted minus expected: negative is a shortage, positive an overage. Null until the shift is closed.</summary>
    public decimal? Difference => CountedAmount - ExpectedAmount;

    public static CashShift Open(int registerId, Guid? cashierUserId, string? cashierName, decimal openingAmount, DateOnly? businessDate = null)
    {
        if (cashierUserId is null)
        {
            throw new DomainException(CashErrors.UserRequired);
        }

        if (openingAmount < 0)
        {
            throw new DomainException(CashErrors.OpeningInvalid);
        }

        return new CashShift
        {
            RegisterId = registerId,
            CashierUserId = cashierUserId.Value,
            CashierName = Text.Optional(cashierName, NameMaxLength, CashErrors.MovementTextTooLong) ?? string.Empty,
            OpeningAmount = openingAmount,
            BusinessDate = businessDate,
        };
    }

    public void Record(CashMovementType type, decimal amount, string? reference, string? note, Guid? userId)
    {
        EnsureOpen();
        if (amount <= 0)
        {
            throw new DomainException(CashErrors.MovementAmountInvalid);
        }

        if (!type.IsInflow() && amount > ExpectedAmount)
        {
            throw new DomainException(CashErrors.MovementInsufficient);
        }

        _movements.Add(CashMovement.Create(type, amount, reference, note, userId));
        Version++;
        MarkUpdated();
    }

    public void Close(decimal countedAmount)
    {
        EnsureOpen();
        if (countedAmount < 0)
        {
            throw new DomainException(CashErrors.CountedInvalid);
        }

        CountedAmount = countedAmount;
        ClosedAtUtc = DateTime.UtcNow;
        Status = CashShiftStatus.Closed;
        Version++;
        MarkUpdated();
    }

    /// <summary>A manager confirms they have looked at the closed shift and its difference.</summary>
    public void Review(Guid? reviewerUserId)
    {
        if (Status != CashShiftStatus.Closed)
        {
            throw new DomainException(CashErrors.ShiftNotClosed);
        }

        if (ReviewedAtUtc is not null)
        {
            throw new DomainException(CashErrors.AlreadyReviewed);
        }

        ReviewedByUserId = reviewerUserId;
        ReviewedAtUtc = DateTime.UtcNow;
        Version++;
        MarkUpdated();
    }

    private void EnsureOpen()
    {
        if (Status != CashShiftStatus.Open)
        {
            throw new DomainException(CashErrors.ShiftNotOpen);
        }
    }
}
