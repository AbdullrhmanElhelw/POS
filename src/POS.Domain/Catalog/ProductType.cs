namespace POS.Domain.Catalog;

/// <summary>Distinguishes sellable POS items from stock-only / raw material items.</summary>
public enum ProductType
{
    Sellable = 1,
    StockOnly = 2,
}
