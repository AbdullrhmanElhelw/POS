using Microsoft.EntityFrameworkCore;
using POS.Application.Common.Paging;
using POS.Application.Modules.Expenses;
using POS.Application.Modules.Expenses.Expenses.Queries.SearchExpenses;
using POS.Domain.Expenses;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Expenses;

public sealed class ExpensesRepository(PosDbContext db) : IExpensesRepository
{
    public Task<ExpenseCategory?> GetCategoryAsync(int id, CancellationToken cancellationToken) =>
        db.ExpenseCategories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<bool> CategoryNameExistsAsync(string name, int? excludedId, CancellationToken cancellationToken) =>
        db.ExpenseCategories.AnyAsync(c => c.Name == name && c.Id != excludedId, cancellationToken);

    public async Task<IReadOnlyList<ExpenseCategoryDto>> ListCategoriesAsync(bool includeInactive, CancellationToken cancellationToken) =>
        await db.ExpenseCategories.AsNoTracking()
            .Where(c => includeInactive || c.IsActive)
            .OrderBy(c => c.Name).ThenBy(c => c.Id)
            .Select(c => new ExpenseCategoryDto(c.Id, c.Name, c.IsActive))
            .ToListAsync(cancellationToken);

    public async Task<ExpensePage> SearchExpensesAsync(SearchExpensesQuery query, CancellationToken cancellationToken)
    {
        var rows =
            from e in db.Expenses.AsNoTracking()
            join c in db.ExpenseCategories.AsNoTracking() on e.CategoryId equals c.Id
            select new ExpenseRow
            {
                Id = e.Id, CategoryId = e.CategoryId, ExpenseDate = e.ExpenseDate, CategoryName = c.Name, Amount = e.Amount,
                Method = e.Method, Description = e.Description, UserName = e.UserName, Status = e.Status,
            };

        if (query.CategoryId is { } categoryId)
        {
            rows = rows.Where(r => r.CategoryId == categoryId);
        }

        if (query.From is { } from)
        {
            rows = rows.Where(r => r.ExpenseDate >= from.Date);
        }

        if (query.To is { } to)
        {
            rows = rows.Where(r => r.ExpenseDate <= to.Date);
        }

        if (query.Term is not null)
        {
            rows = rows.Where(r => r.Description.Contains(query.Term) || r.CategoryName.Contains(query.Term));
        }

        var totalCount = await rows.CountAsync(cancellationToken);
        var totalAmount = await rows.Where(r => r.Status == ExpenseStatus.Approved).SumAsync(r => (decimal?)r.Amount, cancellationToken) ?? 0m;
        var items = await rows
            .OrderByDescending(r => r.ExpenseDate).ThenByDescending(r => r.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(r => new ExpenseDto(r.Id, r.ExpenseDate, r.CategoryName, r.Amount, r.Method, r.Description, r.UserName, r.Status))
            .ToListAsync(cancellationToken);

        return new ExpensePage(new PagedResult<ExpenseDto>(items, totalCount, query.Page, query.PageSize), totalAmount);
    }

    public void AddCategory(ExpenseCategory category) => db.ExpenseCategories.Add(category);

    public Task<Expense?> GetExpenseAsync(int id, CancellationToken cancellationToken) =>
        db.Expenses.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public void AddExpense(Expense expense) => db.Expenses.Add(expense);
}
