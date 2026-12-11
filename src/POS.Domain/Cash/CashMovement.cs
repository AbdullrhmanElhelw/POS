using POS.Domain.Common;

namespace POS.Domain.Cash;

/// <summary>One cash event inside a shift. <see cref="Amount"/> is signed: positive adds cash, negative removes it. Never edited.</summary>
public sealed class CashMovement : Entity
{
    public const int TextMaxLength = 200;

    private CashMovement()
    {
    }

    public CashMovementType Type { get; private set; }

    public decimal Amount { get; private set; }

    public string? Reference { get; private set; }

    public string? Note { get; private set; }

    public Guid? UserId { get; private set; }

    internal static CashMovement Create(CashMovementType type, decimal amount, string? reference, string? note, Guid? userId) => new()
    {
        Type = type,
        Amount = type.IsInflow() ? amount : -amount,
        Reference = Text.Optional(reference, TextMaxLength, CashErrors.MovementTextTooLong),
        Note = Text.Optional(note, TextMaxLength, CashErrors.MovementTextTooLong),
        UserId = userId,
    };
}
