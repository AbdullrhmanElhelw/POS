using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Paging;
using POS.Application.Modules.Catalog.Lookups;
using POS.Application.Modules.Catalog.Products;
using POS.Application.Modules.Catalog.Products.Commands.DeleteProduct;
using POS.Application.Modules.Catalog.Products.Commands.SetProductActive;
using POS.Application.Modules.Catalog.Products.Queries.SearchProducts;

namespace POS.Web.Components.Pages.Products;

public partial class ProductList
{
    private PagedResult<ProductDto>? _page;
    private CatalogLookups _lookups = new([], [], []);
    private IReadOnlyList<string> _errors = [];

    private string? _term;
    private int _categoryId;
    private int _brandId;
    private bool _includeInactive;
    private ProductSortField _sortField = ProductSortField.Name;
    private bool _sortDescending;
    private int _pageNumber = 1;
    private int _pageSize = 20;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override async Task InitializeAsync()
    {
        var lookups = await Sender.Send(new GetCatalogLookupsQuery());
        _lookups = lookups.Value ?? _lookups;
        await LoadAsync();
    }

    private async Task SearchAsync()
    {
        _pageNumber = 1;
        await LoadAsync();
    }

    private async Task SortAsync(ProductSortField field)
    {
        _sortDescending = field == _sortField && !_sortDescending;
        _sortField = field;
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

    private ProductDto? _toggleTarget;
    private bool _importOpen;

    private async Task OnProductsImportedAsync()
    {
        Toasts.Success(L["Import.Done"]);
        await LoadAsync();
    }

    private void AskToggle(ProductDto item) => _toggleTarget = item;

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

    private async Task ToggleActiveAsync(ProductDto product)
    {
        var result = await Sender.Send(new SetProductActiveCommand(product.Id, !product.IsActive));
        _errors = result.Errors;
        await LoadAsync();
    }

    private ProductDto? _deleteTarget;

    private void AskDelete(ProductDto item) => _deleteTarget = item;

    private void CancelDelete() => _deleteTarget = null;

    private async Task ConfirmDeleteAsync()
    {
        var target = _deleteTarget;
        _deleteTarget = null;
        if (target is null)
        {
            return;
        }

        var result = await Sender.Send(new DeleteProductCommand(target.Id));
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
        var result = await Sender.Send(new SearchProductsQuery
        {
            Term = _term,
            CategoryId = _categoryId > 0 ? _categoryId : null,
            BrandId = _brandId > 0 ? _brandId : null,
            IncludeInactive = _includeInactive,
            SortBy = _sortField,
            SortDescending = _sortDescending,
            Page = _pageNumber,
            PageSize = _pageSize,
        });

        _errors = result.Errors;
        _page = result.Value;
    }
}
