using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Expenses;
using POS.Application.Modules.Expenses.Categories.Queries.ListExpenseCategories;
using POS.Application.Modules.Expenses.Expenses.Commands.ApproveExpense;
using POS.Application.Modules.Expenses.Expenses.Commands.RecordExpense;
using POS.Application.Modules.Expenses.Expenses.Commands.RejectExpense;
using POS.Application.Modules.Expenses.Expenses.Queries.SearchExpenses;
using POS.Domain.Expenses;

namespace POS.Web.Components.Pages.Expenses;

public partial class ExpenseList
{
    private ExpensePage? _page;
    private IReadOnlyList<ExpenseCategoryDto> _categories = [];
    private IReadOnlyList<string> _errors = [];

    private string? _term;
    private int _filterCategoryId;
    private DateTime? _from;
    private DateTime? _to;

    private string ExportQuery => $"from={_from:yyyy-MM-dd}&to={_to:yyyy-MM-dd}";
    private int _pageNumber = 1;
    private int _pageSize = 20;

    private int _categoryId;
    private decimal _amount;
    private DateTime _date = DateTime.Today;
    private ExpenseMethod _method = ExpenseMethod.Cash;
    private string? _description;
    private bool _saving;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override async Task InitializeAsync()
    {
        _categories = (await Sender.Send(new ListExpenseCategoriesQuery())).Value ?? [];
        await LoadAsync();
    }

    private async Task SearchAsync()
    {
        _pageNumber = 1;
        await LoadAsync();
    }

    private async Task GoToPageAsync(int page)
    {
        _pageNumber = page;
        await LoadAsync();
    }

    private async Task ChangePageSizeAsync(int pageSize)
    {
        _pageSize = pageSize;
        _pageNumber = 1;
        await LoadAsync();
    }

    private void OnCategoryChanged(ChangeEventArgs e)
    {
        _categoryId = int.TryParse(e.Value?.ToString(), out var id) ? id : 0;
    }

    private async Task SaveAsync()
    {
        if (_saving)
        {
            return;
        }

        _saving = true;
        try
        {
            var result = await Sender.Send(new RecordExpenseCommand
            {
                CategoryId = _categoryId, Amount = _amount, ExpenseDate = _date, Method = _method, Description = _description,
            });

            _errors = result.Errors;
            if (result.IsSuccess)
            {
                _amount = 0;
                _description = null;
                Toasts.Success(L["Common.Saved"]);
                await LoadAsync();
            }
            else if (_errors.Count > 0)
            {
                Toasts.Error(string.Join(" ", _errors.Select(e => L[e].Value)));
            }
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task ReviewAsync(int id, bool approve)
    {
        var result = approve
            ? await Sender.Send(new ApproveExpenseCommand(id))
            : await Sender.Send(new RejectExpenseCommand(id));
        _errors = result.Errors;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var result = await Sender.Send(new SearchExpensesQuery
        {
            Term = _term,
            CategoryId = _filterCategoryId == 0 ? null : _filterCategoryId,
            From = _from,
            To = _to,
            Page = _pageNumber,
            PageSize = _pageSize,
        });

        _page = result.Value;
        if (!result.IsSuccess)
        {
            _errors = result.Errors;
        }
    }
}
