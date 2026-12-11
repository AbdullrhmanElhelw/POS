using POS.Domain.Expenses;

namespace POS.Application.Modules.Expenses;

public sealed record ExpenseCategoryDto(int Id, string Name, bool IsActive);

public sealed record ExpenseDto(
    int Id, DateTime ExpenseDate, string CategoryName, decimal Amount, ExpenseMethod Method, string Description, string UserName, ExpenseStatus Status = ExpenseStatus.Approved);
