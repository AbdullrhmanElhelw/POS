using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Results;
using POS.Application.Modules.Expenses;
using POS.Application.Modules.Expenses.Categories.Commands.CreateExpenseCategory;
using POS.Application.Modules.Expenses.Categories.Commands.SetExpenseCategoryActive;
using POS.Application.Modules.Expenses.Categories.Commands.UpdateExpenseCategory;
using POS.Application.Modules.Expenses.Categories.Queries.ListExpenseCategories;

namespace POS.Web.Components.Pages.Expenses;

public partial class ExpenseCategories
{
    private IReadOnlyList<ExpenseCategoryDto> _categories = [];
    private IReadOnlyList<string> _errors = [];
    private string _name = string.Empty;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override Task InitializeAsync() => LoadAsync();

    private int? _editId;

    private async Task SaveAsync()
    {
        var result = _editId is int id
            ? (Result)await Sender.Send(new UpdateExpenseCategoryCommand(id, _name))
            : await Sender.Send(new CreateExpenseCategoryCommand(_name));
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            CancelEdit();
            await LoadAsync();
        }
    }

    private void StartEdit(ExpenseCategoryDto category)
    {
        _editId = category.Id;
        _name = category.Name;
        _errors = [];
    }

    private void CancelEdit()
    {
        _editId = null;
        _name = string.Empty;
    }

    private ExpenseCategoryDto? _toggleTarget;

    private void AskToggle(ExpenseCategoryDto item) => _toggleTarget = item;

    private void CancelToggle() => _toggleTarget = null;

    private async Task ConfirmToggleAsync()
    {
        var target = _toggleTarget;
        _toggleTarget = null;
        if (target is not null)
        {
            await ToggleAsync(target);
        }
    }

    private async Task ToggleAsync(ExpenseCategoryDto category)
    {
        _errors = (await Sender.Send(new SetExpenseCategoryActiveCommand(category.Id, !category.IsActive))).Errors;
        await LoadAsync();
    }

    private async Task LoadAsync() => _categories = (await Sender.Send(new ListExpenseCategoriesQuery())).Value ?? [];
}
