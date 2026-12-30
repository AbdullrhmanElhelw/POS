using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Paging;
using POS.Application.Modules.Purchasing;
using POS.Application.Modules.Purchasing.Suppliers.Commands.DeleteSupplier;
using POS.Application.Modules.Purchasing.Suppliers.Commands.SetSupplierActive;
using POS.Application.Modules.Purchasing.Suppliers.Queries.SearchSuppliers;

namespace POS.Web.Components.Pages.Suppliers;

public partial class SupplierList
{
    private PagedResult<SupplierDto>? _page;
    private IReadOnlyList<string> _errors = [];

    private string? _term;
    private bool _owedOnly;
    private bool _includeInactive;
    private int _pageNumber = 1;
    private int _pageSize = 20;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override Task InitializeAsync() => LoadAsync();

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

    private SupplierDto? _toggleTarget;

    private void AskToggle(SupplierDto item) => _toggleTarget = item;

    private void CancelToggle() => _toggleTarget = null;

    private async Task ConfirmToggleAsync()
    {
        var target = _toggleTarget;
        _toggleTarget = null;
        if (target is not null)
        {
            await ToggleActiveAsync(target);
        }
    }

    private async Task ToggleActiveAsync(SupplierDto supplier)
    {
        var result = await Sender.Send(new SetSupplierActiveCommand(supplier.Id, !supplier.IsActive));
        _errors = result.Errors;
        await LoadAsync();
    }

    private SupplierDto? _deleteTarget;

    private void AskDelete(SupplierDto item) => _deleteTarget = item;

    private void CancelDelete() => _deleteTarget = null;

    private async Task ConfirmDeleteAsync()
    {
        var target = _deleteTarget;
        _deleteTarget = null;
        if (target is null)
        {
            return;
        }

        var result = await Sender.Send(new DeleteSupplierCommand(target.Id));
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            Toasts.Success(L["Common.Deleted"]);
            await LoadAsync();
        }
        else if (_errors.Count > 0)
        {
            Toasts.Error(string.Join(" ", _errors.Select(e => L[e].Value)));
        }
    }

    private async Task LoadAsync()
    {
        var result = await Sender.Send(new SearchSuppliersQuery
        {
            Term = _term,
            OwedOnly = _owedOnly,
            IncludeInactive = _includeInactive,
            Page = _pageNumber,
            PageSize = _pageSize,
        });

        _errors = result.Errors;
        _page = result.Value;
    }
}
