using POS.Domain.Common;

namespace POS.Domain.Customers;

/// <summary>
/// One line of a customer's account. <see cref="Amount"/> is signed: positive means the customer owes more,
/// negative means the customer paid. The balance is the sum of all entries. Entries are never edited.
/// </summary>
public sealed class CustomerLedgerEntry : Entity
{
    public const int TextMaxLength = 200;

    private CustomerLedgerEntry()
    {
    }

    public int CustomerId { get; private set; }

    public LedgerEntryType Type { get; private set; }

    public decimal Amount { get; private set; }

    public string? Reference { get; private set; }

    public string? Note { get; private set; }

    public Guid? UserId { get; private set; }

    public static CustomerLedgerEntry CreditSale(int customerId, decimal amount, string? reference, Guid? userId)
    {
        if (amount <= 0)
        {
            throw new DomainException(CustomerErrors.ChargeAmountInvalid);
        }

        return new CustomerLedgerEntry
        {
            CustomerId = customerId,
            Type = LedgerEntryType.CreditSale,
            Amount = amount,
            Reference = Text.Optional(reference, TextMaxLength, CustomerErrors.TextTooLong),
            UserId = userId,
        };
    }

    public static CustomerLedgerEntry SalesReturn(int customerId, decimal amount, string? reference, Guid? userId)
    {
        if (amount <= 0)
        {
            throw new DomainException(CustomerErrors.PaymentAmountInvalid);
        }

        return new CustomerLedgerEntry
        {
            CustomerId = customerId,
            Type = LedgerEntryType.Return,
            Amount = -amount,
            Reference = Text.Optional(reference, TextMaxLength, CustomerErrors.TextTooLong),
            UserId = userId,
        };
    }

    public static CustomerLedgerEntry Payment(int customerId, decimal amount, string? reference, string? note, Guid? userId)
    {
        if (amount <= 0)
        {
            throw new DomainException(CustomerErrors.PaymentAmountInvalid);
        }

        return new CustomerLedgerEntry
        {
            CustomerId = customerId,
            Type = LedgerEntryType.Payment,
            Amount = -amount,
            Reference = Text.Optional(reference, TextMaxLength, CustomerErrors.TextTooLong),
            Note = Text.Optional(note, TextMaxLength, CustomerErrors.TextTooLong),
            UserId = userId,
        };
    }
}
