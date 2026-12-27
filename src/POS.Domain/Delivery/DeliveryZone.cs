using POS.Domain.Common;

namespace POS.Domain.Delivery;

public sealed class DeliveryZone : Entity
{
    public const int NameMaxLength = 100;

    private DeliveryZone()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public decimal Fee { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static DeliveryZone Create(string name, decimal fee)
    {
        var zone = new DeliveryZone();
        zone.Update(name, fee, true);
        return zone;
    }

    public void Update(string name, decimal fee, bool isActive)
    {
        if (fee < 0)
        {
            throw new DomainException("Delivery.FeeInvalid");
        }

        Name = Text.Required(name, NameMaxLength, "Delivery.ZoneNameRequired", "Delivery.ZoneNameTooLong");
        Fee = fee;
        IsActive = isActive;
        MarkUpdated();
    }
}
