using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Paging;
using POS.Application.Modules.Sales;
using POS.Application.Modules.Sales.Sales.Queries.SearchSales;

namespace POS.Web.Components.Pages.Sales;

public partial class SaleList
{
    private PagedResult<SaleListItemDto>? _page;
    private IReadOnlyList<string> _errors = [];
    private string? _term;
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
        var result = await Sender.Send(new SearchSalesQuery { Term = _term, Page = _pageNumber, PageSize = _pageSize });
        _errors = result.Errors;
        _page = result.Value;
    }
}
