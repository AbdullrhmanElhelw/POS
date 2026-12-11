using POS.Domain.Common;

namespace POS.Domain.Expenses;

/// <summary>A business expense. It is never edited afterwards; a mistake is fixed by recording the correct one.</summary>
public sealed class Expense : Entity
{
    public const int DescriptionMaxLength = 200;
    public const int NameMaxLength = 100;

    private Expense()
    {
    }

    public int CategoryId { get; private set; }

    public decimal Amount { get; private set; }

    public DateTime ExpenseDate { get; private set; }

    public ExpenseMethod Method { get; private set; }

    public string Description { get; private set; } = string.Empty;

    /// <summary>The shift whose drawer paid for it, when it was a cash expense.</summary>
    public int? ShiftId { get; private set; }

    public ExpenseStatus Status { get; private set; } = ExpenseStatus.Approved;

    public string? ReviewedBy { get; private set; }

    public DateTime? ReviewedAtUtc { get; private set; }

    public Guid? UserId { get; private set; }

    public string UserName { get; private set; } = string.Empty;

    public static Expense Record(
        ExpenseCategory category, decimal amount, DateTime expenseDate, ExpenseMethod method, string? description, int? shiftId, Guid? userId, string? userName, bool needsApproval = false)
    {
        if (!category.IsActive)
        {
            throw new DomainException(ExpenseErrors.CategoryInactive);
        }

        if (amount <= 0)
        {
            throw new DomainException(ExpenseErrors.AmountInvalid);
        }

        if (expenseDate.Date > DateTime.UtcNow.Date.AddDays(1))
        {
            throw new DomainException(ExpenseErrors.DateInvalid);
        }

        return new Expense
        {
            CategoryId = category.Id,
            Amount = amount,
            ExpenseDate = expenseDate.Date,
            Method = method,
            Description = Text.Required(description, DescriptionMaxLength, ExpenseErrors.DescriptionRequired, ExpenseErrors.DescriptionTooLong),
            ShiftId = shiftId,
            UserId = userId,
            Status = needsApproval ? ExpenseStatus.Pending : ExpenseStatus.Approved,
            UserName = Text.Optional(userName, NameMaxLength, ExpenseErrors.DescriptionTooLong) ?? string.Empty,
        };
    }

    /// <summary>Approves a pending expense. A cash expense is charged to <paramref name="shiftId"/>.</summary>
    public void Approve(string? reviewer, int? shiftId)
    {
        EnsurePending();
        Status = ExpenseStatus.Approved;
        ShiftId = shiftId;
        Review(reviewer);
    }

    public void Reject(string? reviewer)
    {
        EnsurePending();
        Status = ExpenseStatus.Rejected;
        Review(reviewer);
    }

    private void Review(string? reviewer)
    {
        ReviewedBy = Text.Optional(reviewer, NameMaxLength, ExpenseErrors.DescriptionTooLong);
        ReviewedAtUtc = DateTime.UtcNow;
        MarkUpdated();
    }

    private void EnsurePending()
    {
        if (Status != ExpenseStatus.Pending)
        {
            throw new DomainException(ExpenseErrors.NotPending);
        }
    }
}
