namespace POS.Domain.Purchasing;

/// <summary>Culture-neutral error codes for suppliers and purchasing; each has a localized message in the UI.</summary>
public static class PurchasingErrors
{
    public const string SupplierNameRequired = "Supplier.Name.Required";
    public const string SupplierNameTooLong = "Supplier.Name.TooLong";
    public const string SupplierContactTooLong = "Supplier.Contact.TooLong";
    public const string SupplierNotFound = "Supplier.NotFound";
    public const string SupplierInUse = "Supplier.InUse";
    public const string SupplierInactive = "Supplier.Inactive";
    public const string ReturnLinesRequired = "Purchase.Return.LinesRequired";
    public const string ReturnDuplicateProduct = "Purchase.Return.DuplicateProduct";
    public const string ReturnQuantityInvalid = "Purchase.Return.QuantityInvalid";
    public const string ReturnCostInvalid = "Purchase.Return.CostInvalid";
    public const string ReturnReasonTooLong = "Purchase.Return.ReasonTooLong";
    public const string PaymentAmountInvalid = "Supplier.Payment.AmountInvalid";
    public const string PaymentExceedsBalance = "Supplier.Payment.ExceedsBalance";
    public const string PaymentTextTooLong = "Supplier.Payment.TextTooLong";
    public const string OrderNotFound = "Purchase.NotFound";
    public const string OrderNeedsLines = "Purchase.Lines.Required";
    public const string OrderDuplicateProduct = "Purchase.Lines.DuplicateProduct";
    public const string OrderQuantityInvalid = "Purchase.Quantity.Invalid";
    public const string OrderCostInvalid = "Purchase.Cost.Invalid";
    public const string OrderNotesTooLong = "Purchase.Notes.TooLong";
    public const string OrderWrongStatus = "Purchase.Status.Invalid";
    public const string ReceiveNothing = "Purchase.Receive.Nothing";
    public const string ReceiveUnknownProduct = "Purchase.Receive.UnknownProduct";
    public const string ReceiveTooMuch = "Purchase.Receive.TooMuch";
    public const string InvoiceNumberTooLong = "Purchase.InvoiceNumber.TooLong";
}
