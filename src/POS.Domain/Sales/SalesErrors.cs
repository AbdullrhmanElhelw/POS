namespace POS.Domain.Sales;

/// <summary>Culture-neutral error codes for sales; each has a localized message in the UI.</summary>
public static class SalesErrors
{
    public const string NotFound = "Sales.NotFound";
    public const string LinesRequired = "Sales.Lines.Required";
    public const string DuplicateProduct = "Sales.Lines.DuplicateProduct";
    public const string QuantityInvalid = "Sales.Quantity.Invalid";
    public const string PriceInvalid = "Sales.Price.Invalid";
    public const string LineDiscountInvalid = "Sales.LineDiscount.Invalid";
    public const string DiscountLimitExceeded = "Sales.DiscountLimit.Exceeded";
    public const string InvoiceDiscountInvalid = "Sales.InvoiceDiscount.Invalid";
    public const string TotalInvalid = "Sales.Total.Invalid";
    public const string PaymentInvalid = "Sales.Payment.Invalid";
    public const string PaymentShort = "Sales.Payment.Short";
    public const string PaymentExceedsTotal = "Sales.Payment.ExceedsTotal";
    public const string CreditNeedsCustomer = "Sales.Credit.NeedsCustomer";
    public const string CreditNotAllowed = "Sales.Credit.NotAllowed";
    public const string DiscountNotAllowed = "Sales.Discount.NotAllowed";
    public const string ReturnNothing = "Sales.Return.Nothing";
    public const string ReturnLineNotFound = "Sales.Return.LineNotFound";
    public const string ReturnQuantityExceeded = "Sales.Return.QuantityExceeded";
    public const string ReturnNeedsCustomer = "Sales.Return.NeedsCustomer";
    public const string ReturnReasonTooLong = "Sales.Return.ReasonTooLong";
    public const string ReturnReasonRequired = "Sales.Return.ReasonRequired";
    public const string ProductDiscountNotAllowed = "Sales.Product.DiscountNotAllowed";
    public const string VoidAlreadyDone = "Sales.Void.AlreadyDone";
    public const string VoidHasReturns = "Sales.Void.HasReturns";
    public const string VoidReasonRequired = "Sales.Void.ReasonRequired";
    public const string VoidReasonTooLong = "Sales.Void.ReasonTooLong";
    public const string SaleVoided = "Sales.Void.SaleIsVoided";
    public const string ProductNotFound = "Sales.Product.NotFound";
    public const string ProductInactive = "Sales.Product.Inactive";
}
