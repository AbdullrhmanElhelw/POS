namespace POS.Domain.Sales;

public enum PaymentMethod
{
    Cash = 1,
    Card = 2,

    /// <summary>The unpaid part of a sale, added to the customer's account.</summary>
    Credit = 3,
}
