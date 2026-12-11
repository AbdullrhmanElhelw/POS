namespace POS.Domain.Customers;

public enum LedgerEntryType
{
    /// <summary>A sale that was not paid in full; increases what the customer owes.</summary>
    CreditSale = 1,

    /// <summary>Money received from the customer; decreases what the customer owes.</summary>
    Payment = 2,

    /// <summary>Money credited to the customer because goods were returned.</summary>
    Return = 3,
}
