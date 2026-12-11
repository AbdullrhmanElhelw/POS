namespace POS.Domain.Expenses;

/// <summary>Numeric values are stored in the database, so never renumber them.</summary>
public enum ExpenseStatus
{
    Approved = 1,
    Pending = 2,
    Rejected = 3,
}
