using POS.Domain.Common;

namespace POS.Domain.Settings;

/// <summary>A named preparation station (e.g., Grill, Pizza, Bar) that groups categories and routes to one printer.</summary>
public sealed class Kitchen : Entity
{
    public const int NameMaxLength = 100;

    private Kitchen()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public int? KitchenPrinterId { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static Kitchen Create(string name, int? kitchenPrinterId = null, bool isActive = true)
    {
        var kitchen = new Kitchen();
        kitchen.Update(name, kitchenPrinterId, isActive);
        return kitchen;
    }

    public void Update(string name, int? kitchenPrinterId, bool isActive)
    {
        Name = Text.Required(name, NameMaxLength, SettingsErrors.BusinessNameRequired, SettingsErrors.BusinessNameTooLong);
        KitchenPrinterId = kitchenPrinterId is > 0 ? kitchenPrinterId : null;
        IsActive = isActive;
        MarkUpdated();
    }
}
