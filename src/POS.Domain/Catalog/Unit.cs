using POS.Domain.Common;

namespace POS.Domain.Catalog;

/// <summary>A unit of measure such as piece or kilogram.</summary>
public sealed class Unit : Entity
{
    public const int NameMaxLength = 50;
    public const int SymbolMaxLength = 10;

    private Unit()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Symbol { get; private set; } = string.Empty;

    public static Unit Create(string name, string symbol) => new()
    {
        Name = ValidName(name),
        Symbol = ValidSymbol(symbol),
    };

    public void Update(string name, string symbol)
    {
        Name = ValidName(name);
        Symbol = ValidSymbol(symbol);
        MarkUpdated();
    }

    private static string ValidName(string name) =>
        Text.Required(name, NameMaxLength, CatalogErrors.NameRequired, CatalogErrors.NameTooLong);

    private static string ValidSymbol(string symbol) =>
        Text.Required(symbol, SymbolMaxLength, CatalogErrors.NameRequired, CatalogErrors.NameTooLong);
}
