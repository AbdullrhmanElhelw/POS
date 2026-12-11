using POS.Application.Modules.Cash.Registers.Commands.CreateRegister;
using POS.Application.Modules.Cash.Shifts.Commands.OpenShift;
using POS.Application.Modules.Cash.Shifts.Queries.GetShift;
using POS.Application.Modules.Expenses.Categories.Commands.CreateExpenseCategory;
using POS.Application.Modules.Expenses.Categories.Commands.SetExpenseCategoryActive;
using POS.Application.Modules.Expenses.Expenses.Commands.RecordExpense;
using POS.Application.Modules.Expenses.Expenses.Queries.SearchExpenses;
using POS.Domain.Cash;
using POS.Domain.Expenses;
using POS.UnitTests.Support;

namespace POS.UnitTests.Expenses;

public class ExpenseTests : IAsyncLifetime
{
    private TestApp _app = null!;
    private int _categoryId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _app.User.UserId = Guid.NewGuid();
        _categoryId = (await _app.Sender.Send(new CreateExpenseCategoryCommand("إيجار"))).Value;
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private async Task<int> OpenShiftAsync()
    {
        var register = (await _app.Sender.Send(new CreateRegisterCommand { Name = "R1" })).Value;
        return (await _app.Sender.Send(new OpenShiftCommand(register, 500))).Value;
    }

    [Fact]
    public async Task A_cash_expense_leaves_the_open_shift()
    {
        var shiftId = await OpenShiftAsync();
        var result = await _app.Sender.Send(new RecordExpenseCommand { CategoryId = _categoryId, Amount = 120, Description = "فاتورة كهرباء" });
        var shift = (await _app.Sender.Send(new GetShiftQuery(shiftId))).Value!;

        Assert.True(result.IsSuccess);
        Assert.Equal(380, shift.ExpectedAmount);
        Assert.Contains(shift.Movements, m => m.Type == CashMovementType.Expense);
    }

    [Fact]
    public async Task A_cash_expense_needs_an_open_shift()
    {
        var result = await _app.Sender.Send(new RecordExpenseCommand { CategoryId = _categoryId, Amount = 10, Description = "x" });

        Assert.Contains(CashErrors.NoOpenShift, result.Errors);
    }

    [Fact]
    public async Task A_non_cash_expense_does_not_touch_the_drawer()
    {
        var shiftId = await OpenShiftAsync();
        await _app.Sender.Send(new RecordExpenseCommand { CategoryId = _categoryId, Amount = 900, Method = ExpenseMethod.Other, Description = "تحويل بنكي" });
        var shift = (await _app.Sender.Send(new GetShiftQuery(shiftId))).Value!;

        Assert.Equal(500, shift.ExpectedAmount);
    }

    [Fact]
    public async Task Category_names_are_unique_and_inactive_categories_cannot_be_used()
    {
        var duplicate = await _app.Sender.Send(new CreateExpenseCategoryCommand("إيجار"));
        await _app.Sender.Send(new SetExpenseCategoryActiveCommand(_categoryId, false));
        var used = await _app.Sender.Send(new RecordExpenseCommand { CategoryId = _categoryId, Amount = 10, Method = ExpenseMethod.Other, Description = "x" });

        Assert.Contains(ExpenseErrors.CategoryNameDuplicate, duplicate.Errors);
        Assert.Contains(ExpenseErrors.CategoryInactive, used.Errors);
    }

    [Fact]
    public async Task Search_returns_the_total_of_all_matches()
    {
        await OpenShiftAsync();
        await _app.Sender.Send(new RecordExpenseCommand { CategoryId = _categoryId, Amount = 100, Description = "أ" });
        await _app.Sender.Send(new RecordExpenseCommand { CategoryId = _categoryId, Amount = 50, Description = "ب" });
        var page = (await _app.Sender.Send(new SearchExpensesQuery { PageSize = 1 })).Value!;

        Assert.Equal(150, page.TotalAmount);
        Assert.Equal(2, page.Page.TotalCount);
        Assert.Single(page.Page.Items);
    }

    [Fact]
    public async Task The_amount_must_be_positive()
    {
        var result = await _app.Sender.Send(new RecordExpenseCommand { CategoryId = _categoryId, Amount = 0, Description = "x" });

        Assert.Contains(ExpenseErrors.AmountInvalid, result.Errors);
    }
}
