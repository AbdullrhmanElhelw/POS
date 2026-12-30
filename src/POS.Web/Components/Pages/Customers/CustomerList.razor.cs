using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Paging;
using POS.Application.Modules.Customers;
using POS.Application.Modules.Customers.Customers.Commands.DeleteCustomer;
using POS.Application.Modules.Customers.Customers.Commands.SetCustomerActive;
using POS.Application.Modules.Customers.Customers.Queries.SearchCustomers;

namespace POS.Web.Components.Pages.Customers;

public partial class CustomerList
{
    private PagedResult<CustomerDto>? _page;
    private IReadOnlyList<string> _errors = [];

    private string? _term;
    private bool _owingOnly;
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

    private CustomerDto? _toggleTarget;

    private void AskToggle(CustomerDto item) => _toggleTarget = item;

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

    private async Task ToggleActiveAsync(CustomerDto customer)
    {
        var result = await Sender.Send(new SetCustomerActiveCommand(customer.Id, !customer.IsActive));
        _errors = result.Errors;
        await LoadAsync();
    }

    private CustomerDto? _deleteTarget;

    private void AskDelete(CustomerDto item) => _deleteTarget = item;

    private void CancelDelete() => _deleteTarget = null;

    private async Task ConfirmDeleteAsync()
    {
        var target = _deleteTarget;
        _deleteTarget = null;
        if (target is null)
        {
            return;
        }

        var result = await Sender.Send(new DeleteCustomerCommand(target.Id));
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
        var result = await Sender.Send(new SearchCustomersQuery
        {
            Term = _term,
            OwingOnly = _owingOnly,
            IncludeInactive = _includeInactive,
            Page = _pageNumber,
            PageSize = _pageSize,
        });

        _errors = result.Errors;
        _page = result.Value;
    }
}
