namespace POS.Domain.Cash;

public enum CashMovementType
{
    /// <summary>Cash received from a sale.</summary>
    Sale = 1,

    /// <summary>Cash added to the drawer by hand.</summary>
    Deposit = 2,

    /// <summary>Cash taken out of the drawer by hand.</summary>
    Withdrawal = 3,

    /// <summary>Cash paid out for an expense.</summary>
    Expense = 4,

    /// <summary>Cash paid back to a customer for a return.</summary>
    Refund = 5,
}
