using POS.Domain.Common;

namespace POS.Domain.Delivery;

public sealed class DeliveryDriver : Entity
{
    public const int NameMaxLength = 100;
    public const int PhoneMaxLength = 30;

    private DeliveryDriver()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string? Phone { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static DeliveryDriver Create(string name, string? phone)
    {
        var driver = new DeliveryDriver();
        driver.Update(name, phone, true);
        return driver;
    }

    public void Update(string name, string? phone, bool isActive)
    {
        Name = Text.Required(name, NameMaxLength, "Delivery.DriverNameRequired", "Delivery.DriverNameTooLong");
        Phone = Text.Optional(phone, PhoneMaxLength, "Delivery.DriverPhoneTooLong");
        IsActive = isActive;
        MarkUpdated();
    }
}
