using POS.Domain.Common;

namespace POS.Domain.Catalog;

/// <summary>An amount of money. Never negative.</summary>
public readonly record struct Money
{
    public static Money Zero => default;

    public decimal Amount { get; }

    private Money(decimal amount) => Amount = amount;

    public static Money From(decimal amount, string negativeError) =>
        amount < 0 ? throw new DomainException(negativeError) : new Money(decimal.Round(amount, 4));
}
