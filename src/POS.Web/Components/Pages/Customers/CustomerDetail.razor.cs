using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Paging;
using POS.Application.Modules.Customers;
using POS.Application.Modules.Customers.Customers.Queries.GetCustomer;
using POS.Application.Modules.Customers.Customers.Queries.GetCustomerLedger;

namespace POS.Web.Components.Pages.Customers;

public partial class CustomerDetail
{
    private CustomerDto? _customer;
    private PagedResult<LedgerEntryDto>? _ledger;
    private bool _notFound;
    private int _pageNumber = 1;
    private int _pageSize = 20;

    [Parameter]
    public int Id { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override async Task ParametersChangedAsync()
    {
        var customer = await Sender.Send(new GetCustomerQuery(Id));
        _notFound = !customer.IsSuccess;
        _customer = customer.Value;
        if (_customer is not null)
        {
            await LoadLedgerAsync();
        }
    }

    private async Task GoToPageAsync(int page)
    {
        _pageNumber = page;
        await LoadLedgerAsync();
    }

    private async Task ChangePageSizeAsync(int pageSize)
    {
        _pageSize = pageSize;
        _pageNumber = 1;
        await LoadLedgerAsync();
    }

    private async Task LoadLedgerAsync() =>
        _ledger = (await Sender.Send(new GetCustomerLedgerQuery(Id, _pageNumber, _pageSize))).Value;
}
