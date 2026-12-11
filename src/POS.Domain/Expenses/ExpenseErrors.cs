namespace POS.Domain.Expenses;

public static class ExpenseErrors
{
    public const string CategoryNameRequired = "Expense.Category.NameRequired";
    public const string CategoryNameTooLong = "Expense.Category.NameTooLong";
    public const string CategoryNameDuplicate = "Expense.Category.NameDuplicate";
    public const string CategoryNotFound = "Expense.Category.NotFound";
    public const string CategoryInactive = "Expense.Category.Inactive";
    public const string NotFound = "Expense.NotFound";
    public const string NotPending = "Expense.NotPending";
    public const string AmountInvalid = "Expense.Amount.Invalid";
    public const string DescriptionRequired = "Expense.Description.Required";
    public const string DescriptionTooLong = "Expense.Description.TooLong";
    public const string DateInvalid = "Expense.Date.Invalid";
}
