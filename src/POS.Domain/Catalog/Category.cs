using POS.Domain.Common;

namespace POS.Domain.Catalog;

public sealed class Category : Entity
{
    public const int NameMaxLength = 100;

    private Category()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public int? ParentCategoryId { get; private set; }

    public int? KitchenId { get; private set; }

    public static Category Create(string name, int? parentCategoryId = null) =>
        new() { Name = ValidName(name), ParentCategoryId = parentCategoryId };

    public void SetParent(int? parentCategoryId)
    {
        ParentCategoryId = parentCategoryId;
        MarkUpdated();
    }

    public void SetKitchen(int? kitchenId)
    {
        KitchenId = kitchenId is > 0 ? kitchenId : null;
        MarkUpdated();
    }

    public void Rename(string name)
    {
        Name = ValidName(name);
        MarkUpdated();
    }

    private static string ValidName(string name) =>
        Text.Required(name, NameMaxLength, CatalogErrors.NameRequired, CatalogErrors.NameTooLong);
}
