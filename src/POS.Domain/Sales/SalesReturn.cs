using POS.Domain.Common;

namespace POS.Domain.Sales;

/// <summary>One return against a sale. It is never edited afterwards.</summary>
public sealed class SalesReturn : Entity
{
    public const int ReasonMaxLength = 200;

    private readonly List<SalesReturnItem> _items = [];

    private SalesReturn()
    {
    }

    public string Number { get; private set; } = string.Empty;

    public int ShiftId { get; private set; }

    public Guid UserId { get; private set; }

    public string UserName { get; private set; } = string.Empty;

    public string? Reason { get; private set; }

    public RefundMethod Method { get; private set; }

    public decimal Total { get; private set; }

    /// <summary>The part that reduced what the customer still owed on a credit sale.</summary>
    public decimal DebtReduced { get; private set; }

    /// <summary>Cash that left the drawer.</summary>
    public decimal CashRefunded { get; private set; }

    /// <summary>Everything credited to the customer account: reduced debt plus any kept credit.</summary>
    public decimal AccountCredited { get; private set; }

    public IReadOnlyList<SalesReturnItem> Items => _items;

    internal static SalesReturn Create(
        int shiftId, Guid userId, string? userName, string? reason, RefundMethod method, decimal debtReduced,
        IEnumerable<SalesReturnItem> items)
    {
        var result = new SalesReturn
        {
            Number = $"RET-{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            ShiftId = shiftId,
            UserId = userId,
            UserName = Text.Optional(userName, Sale.NameMaxLength, SalesErrors.ReturnReasonTooLong) ?? string.Empty,
            Reason = Text.Optional(reason, ReasonMaxLength, SalesErrors.ReturnReasonTooLong),
            Method = method,
            DebtReduced = debtReduced,
        };

        result._items.AddRange(items);
        result.Total = result._items.Sum(i => i.Amount);
        var rest = result.Total - debtReduced;
        result.CashRefunded = method == RefundMethod.Cash ? rest : 0;
        result.AccountCredited = method == RefundMethod.Account ? result.Total : debtReduced;
        return result;
    }
}
