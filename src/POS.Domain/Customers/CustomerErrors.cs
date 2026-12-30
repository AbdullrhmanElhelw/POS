namespace POS.Domain.Customers;

/// <summary>Culture-neutral error codes for customers; each has a localized message in the UI.</summary>
public static class CustomerErrors
{
    public const string NameRequired = "Customer.Name.Required";
    public const string NameTooLong = "Customer.Name.TooLong";
    public const string TextTooLong = "Customer.Text.TooLong";
    public const string CreditLimitInvalid = "Customer.CreditLimit.Invalid";
    public const string NotFound = "Customer.NotFound";
    public const string CustomerInUse = "Customer.InUse";
    public const string Inactive = "Customer.Inactive";
    public const string CreditLimitExceeded = "Customer.CreditLimit.Exceeded";
    public const string PaymentAmountInvalid = "Customer.Payment.AmountInvalid";
    public const string PaymentExceedsBalance = "Customer.Payment.ExceedsBalance";
    public const string ChargeAmountInvalid = "Customer.Charge.AmountInvalid";
}
