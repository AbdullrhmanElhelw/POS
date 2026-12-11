using POS.Domain.Common;

namespace POS.Domain.Catalog;

public sealed class Brand : Entity
{
    public const int NameMaxLength = 100;

    private Brand()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public static Brand Create(string name) => new() { Name = ValidName(name) };

    public void Rename(string name)
    {
        Name = ValidName(name);
        MarkUpdated();
    }

    private static string ValidName(string name) =>
        Text.Required(name, NameMaxLength, CatalogErrors.NameRequired, CatalogErrors.NameTooLong);
}
