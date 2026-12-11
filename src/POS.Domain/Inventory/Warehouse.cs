using POS.Domain.Common;

namespace POS.Domain.Inventory;

public sealed class Warehouse : Entity
{
    public const int NameMaxLength = 100;
    public const int CodeMaxLength = 20;

    private Warehouse()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public bool IsActive { get; private set; } = true;

    public static Warehouse Create(string name, string code)
    {
        var warehouse = new Warehouse();
        warehouse.Rename(name, code);
        return warehouse;
    }

    public void Rename(string name, string code)
    {
        Name = Text.Required(name, NameMaxLength, InventoryErrors.WarehouseNameRequired, InventoryErrors.WarehouseNameTooLong);
        Code = Text.Required(code, CodeMaxLength, InventoryErrors.WarehouseCodeRequired, InventoryErrors.WarehouseCodeTooLong).ToUpperInvariant();
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }
}
