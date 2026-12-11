using POS.Domain.Common;

namespace POS.Domain.Purchasing;

/// <summary>Money paid to a supplier. It lowers the supplier balance and is never edited afterwards.</summary>
public sealed class SupplierPayment : Entity
{
    public const int TextMaxLength = 200;

    private SupplierPayment()
    {
    }

    public int SupplierId { get; private set; }

    public decimal Amount { get; private set; }

    public string? Method { get; private set; }

    public string? Reference { get; private set; }

    public string? Note { get; private set; }

    public Guid? PaidByUserId { get; private set; }

    public DateTime PaidAtUtc { get; private set; } = DateTime.UtcNow;

    public static SupplierPayment Record(int supplierId, decimal amount, string? method, string? reference, string? note, Guid? userId)
    {
        if (amount <= 0)
        {
            throw new DomainException(PurchasingErrors.PaymentAmountInvalid);
        }

        return new SupplierPayment
        {
            SupplierId = supplierId,
            Amount = amount,
            Method = Text.Optional(method, TextMaxLength, PurchasingErrors.PaymentTextTooLong),
            Reference = Text.Optional(reference, TextMaxLength, PurchasingErrors.PaymentTextTooLong),
            Note = Text.Optional(note, TextMaxLength, PurchasingErrors.PaymentTextTooLong),
            PaidByUserId = userId,
        };
    }
}
