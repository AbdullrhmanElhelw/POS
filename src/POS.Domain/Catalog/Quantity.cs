using POS.Domain.Common;

namespace POS.Domain.Catalog;

/// <summary>An amount of stock in the product's unit. Never negative.</summary>
public readonly record struct Quantity
{
    public static Quantity Zero => default;

    public decimal Value { get; }

    private Quantity(decimal value) => Value = value;

    public static Quantity From(decimal value, string negativeError) =>
        value < 0 ? throw new DomainException(negativeError) : new Quantity(decimal.Round(value, 4));
}
