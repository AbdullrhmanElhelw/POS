using POS.Domain.Common;

namespace POS.Domain.Sales;

public sealed class RestaurantTable : Entity
{
    public const int NameMaxLength = 60;
    public const int CodeMaxLength = 20;

    private RestaurantTable()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public int Capacity { get; private set; } = 4;

    public int? SectionId { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static RestaurantTable Create(string name, string code, int capacity, int? sectionId = null)
    {
        var table = new RestaurantTable();
        table.Update(name, code, capacity, isActive: true, sectionId: sectionId);
        return table;
    }

    public void Update(string name, string code, int capacity, bool isActive, int? sectionId = null)
    {
        if (capacity < 1 || capacity > 100)
        {
            throw new DomainException("Tables.CapacityInvalid");
        }

        Name = Text.Required(name, NameMaxLength, "Tables.NameRequired", "Tables.NameTooLong");
        Code = Text.Required(code, CodeMaxLength, "Tables.CodeRequired", "Tables.CodeTooLong");
        Capacity = capacity;
        SectionId = sectionId;
        IsActive = isActive;
        MarkUpdated();
    }
}
