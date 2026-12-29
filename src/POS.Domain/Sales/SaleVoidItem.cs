using POS.Domain.Common;

namespace POS.Domain.Sales;

/// <summary>Records a partial or single-item void on a sale without cancelling the entire invoice.</summary>
public sealed class SaleVoidItem : Entity
{
    public const int ReasonMaxLength = 300;
    public const int NameMaxLength = 200;

    private SaleVoidItem()
    {
    }

    public int SaleId { get; private set; }

    public int ProductId { get; private set; }

    public string ProductName { get; private set; } = string.Empty;

    public decimal Quantity { get; private set; }

    public decimal Amount { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public string? VoidedBy { get; private set; }

    public DateTime VoidedAtUtc { get; private set; }

    internal static SaleVoidItem Create(int productId, string productName, decimal quantity, decimal amount, string reason, string? voidedBy) =>
        new()
        {
            ProductId = productId,
            ProductName = Text.Required(productName, NameMaxLength, SalesErrors.ReturnLineNotFound, SalesErrors.ReturnLineNotFound),
            Quantity = quantity,
            Amount = amount,
            Reason = Text.Required(reason, ReasonMaxLength, SalesErrors.VoidReasonRequired, SalesErrors.VoidReasonTooLong),
            VoidedBy = Text.Optional(voidedBy, 100, SalesErrors.PaymentInvalid),
            VoidedAtUtc = DateTime.UtcNow,
        };
}
