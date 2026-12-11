using POS.Domain.Common;

namespace POS.Domain.Expenses;

public sealed class ExpenseCategory : Entity
{
    public const int NameMaxLength = 100;

    private ExpenseCategory()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public bool IsActive { get; private set; } = true;

    public static ExpenseCategory Create(string name) => new()
    {
        Name = Text.Required(name, NameMaxLength, ExpenseErrors.CategoryNameRequired, ExpenseErrors.CategoryNameTooLong),
    };

    public void Rename(string name)
    {
        Name = Text.Required(name, NameMaxLength, ExpenseErrors.CategoryNameRequired, ExpenseErrors.CategoryNameTooLong);
        MarkUpdated();
    }

    public void SetActive(bool active)
    {
        IsActive = active;
        MarkUpdated();
    }
}
