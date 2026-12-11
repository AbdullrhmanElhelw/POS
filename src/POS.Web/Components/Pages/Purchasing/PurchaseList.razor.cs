using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Paging;
using POS.Application.Modules.Purchasing;
using POS.Application.Modules.Purchasing.Orders.Queries.SearchPurchaseOrders;
using POS.Domain.Purchasing;

namespace POS.Web.Components.Pages.Purchasing;

public partial class PurchaseList
{
    private PagedResult<PurchaseOrderDto>? _page;
    private IReadOnlyList<string> _errors = [];

    private string? _term;
    private PurchaseOrderStatus? _status;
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

    private async Task LoadAsync()
    {
        var result = await Sender.Send(new SearchPurchaseOrdersQuery
        {
            Term = _term,
            Status = _status,
            Page = _pageNumber,
            PageSize = _pageSize,
        });

        _errors = result.Errors;
        _page = result.Value;
    }
}
