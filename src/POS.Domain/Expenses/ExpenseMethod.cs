namespace POS.Domain.Expenses;

public enum ExpenseMethod
{
    /// <summary>Paid from the cashier's open shift; it also leaves the cash drawer.</summary>
    Cash = 1,

    /// <summary>Paid some other way (bank, card, transfer); the drawer is not touched.</summary>
    Other = 2,
}
