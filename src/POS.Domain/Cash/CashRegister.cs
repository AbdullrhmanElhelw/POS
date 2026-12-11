using POS.Domain.Common;

namespace POS.Domain.Cash;

public sealed class CashRegister : Entity
{
    public const int NameMaxLength = 100;

    private CashRegister()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public bool IsActive { get; private set; } = true;

    public static CashRegister Create(string name)
    {
        var register = new CashRegister();
        register.Rename(name);
        return register;
    }

    public void Rename(string name)
    {
        Name = Text.Required(name, NameMaxLength, CashErrors.RegisterNameRequired, CashErrors.RegisterNameTooLong);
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
