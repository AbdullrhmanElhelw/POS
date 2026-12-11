namespace POS.Domain.Sales;

/// <summary>How the part of a refund that is not a reduction of unpaid credit goes back to the customer.</summary>
public enum RefundMethod
{
    /// <summary>Paid out of the cashier's open shift.</summary>
    Cash = 1,

    /// <summary>Kept as a credit on the customer's account.</summary>
    Account = 2,
}
