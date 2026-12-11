using POS.Application.Modules.Expenses;
using POS.Application.Modules.Cash.Registers.Commands.CreateRegister;
using POS.Application.Modules.Cash.Shifts.Commands.OpenShift;
using POS.Application.Modules.Cash.Shifts.Queries.GetShift;
using POS.Application.Modules.Expenses.Categories.Commands.CreateExpenseCategory;
using POS.Application.Modules.Expenses.Expenses.Commands.ApproveExpense;
using POS.Application.Modules.Expenses.Expenses.Commands.RecordExpense;
using POS.Application.Modules.Expenses.Expenses.Commands.RejectExpense;
using POS.Application.Modules.Expenses.Expenses.Queries.SearchExpenses;
using POS.Application.Modules.Settings.Commands.UpdateExpenseApproval;
using POS.Domain.Expenses;
using POS.UnitTests.Support;

namespace POS.UnitTests.Expenses;

public class ExpenseApprovalTests : IAsyncLifetime
{
    private TestApp _app = null!;
    private int _categoryId;
    private int _shiftId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _app.User.UserId = Guid.NewGuid();
        _categoryId = (await _app.Sender.Send(new CreateExpenseCategoryCommand("إيجار"))).Value;
        var register = (await _app.Sender.Send(new CreateRegisterCommand { Name = "R1" })).Value;
        _shiftId = (await _app.Sender.Send(new OpenShiftCommand(register, 500))).Value;
        await _app.Sender.Send(new UpdateExpenseApprovalCommand(true));
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private async Task<ExpenseDto> RecordAsPlainUserAsync(decimal amount)
    {
        _app.User.Permissions = POS.Domain.Identity.Permissions.All.Where(p => p != POS.Domain.Identity.Permissions.ExpensesApprove).ToArray();
        await _app.Sender.Send(new RecordExpenseCommand { CategoryId = _categoryId, Amount = amount, Description = "x" });
        _app.User.Permissions = POS.Domain.Identity.Permissions.All.ToArray();
        return await LastAsync();
    }

    private async Task<ExpenseDto> LastAsync()
    {
        var page = (await _app.Sender.Send(new SearchExpensesQuery { PageSize = 50 })).Value!;
        return page.Page.Items.OrderByDescending(e => e.Id).First();
    }

    [Fact]
    public async Task An_expense_waits_for_approval_when_the_rule_is_on()
    {
        var expense = await RecordAsPlainUserAsync(100);
        var shift = (await _app.Sender.Send(new GetShiftQuery(_shiftId))).Value!;

        Assert.Equal(ExpenseStatus.Pending, expense.Status);
        Assert.Equal(500, shift.ExpectedAmount);
    }

    [Fact]
    public async Task A_pending_expense_is_not_counted_in_the_total()
    {
        await RecordAsPlainUserAsync(100);
        var page = (await _app.Sender.Send(new SearchExpensesQuery { PageSize = 50 })).Value!;

        Assert.Equal(0, page.TotalAmount);
    }

    [Fact]
    public async Task Approving_charges_the_drawer_and_counts_the_amount()
    {
        var expense = await RecordAsPlainUserAsync(100);
        var result = await _app.Sender.Send(new ApproveExpenseCommand(expense.Id));
        var shift = (await _app.Sender.Send(new GetShiftQuery(_shiftId))).Value!;
        var page = (await _app.Sender.Send(new SearchExpensesQuery { PageSize = 50 })).Value!;

        Assert.True(result.IsSuccess);
        Assert.Equal(400, shift.ExpectedAmount);
        Assert.Equal(100, page.TotalAmount);
    }

    [Fact]
    public async Task Rejecting_leaves_the_drawer_untouched()
    {
        var expense = await RecordAsPlainUserAsync(100);
        await _app.Sender.Send(new RejectExpenseCommand(expense.Id));
        var shift = (await _app.Sender.Send(new GetShiftQuery(_shiftId))).Value!;

        Assert.Equal(500, shift.ExpectedAmount);
        Assert.Equal(ExpenseStatus.Rejected, (await LastAsync()).Status);
    }

    [Fact]
    public async Task A_reviewed_expense_cannot_be_reviewed_again()
    {
        var expense = await RecordAsPlainUserAsync(100);
        await _app.Sender.Send(new RejectExpenseCommand(expense.Id));
        var again = await _app.Sender.Send(new ApproveExpenseCommand(expense.Id));

        Assert.Contains(ExpenseErrors.NotPending, again.Errors);
    }

    [Fact]
    public async Task An_unknown_expense_is_not_found()
    {
        var result = await _app.Sender.Send(new ApproveExpenseCommand(999));

        Assert.Contains(ExpenseErrors.NotFound, result.Errors);
    }
}
