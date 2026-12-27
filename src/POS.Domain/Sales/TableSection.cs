using POS.Domain.Common;

namespace POS.Domain.Sales;

public sealed class TableSection : Entity
{
    public const int NameMaxLength = 80;

    private TableSection()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public int DisplayOrder { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static TableSection Create(string name, int displayOrder = 0)
    {
        var section = new TableSection();
        section.Update(name, displayOrder, true);
        return section;
    }

    public void Update(string name, int displayOrder, bool isActive)
    {
        Name = Text.Required(name, NameMaxLength, "Tables.SectionNameRequired", "Tables.SectionNameTooLong");
        DisplayOrder = displayOrder;
        IsActive = isActive;
        MarkUpdated();
    }
}
