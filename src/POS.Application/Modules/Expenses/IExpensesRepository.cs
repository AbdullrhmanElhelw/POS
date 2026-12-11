using POS.Application.Modules.Expenses.Expenses.Queries.SearchExpenses;
using POS.Domain.Expenses;

namespace POS.Application.Modules.Expenses;

public interface IExpensesRepository
{
    Task<ExpenseCategory?> GetCategoryAsync(int id, CancellationToken cancellationToken);

    Task<bool> CategoryNameExistsAsync(string name, int? excludedId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ExpenseCategoryDto>> ListCategoriesAsync(bool includeInactive, CancellationToken cancellationToken);

    Task<ExpensePage> SearchExpensesAsync(SearchExpensesQuery query, CancellationToken cancellationToken);

    void AddCategory(ExpenseCategory category);

    Task<Expense?> GetExpenseAsync(int id, CancellationToken cancellationToken);

    void AddExpense(Expense expense);
}
