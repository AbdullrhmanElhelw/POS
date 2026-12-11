using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Products;
using POS.Application.Modules.Catalog.Products.Queries.SearchProducts;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Application.Modules.Inventory.Warehouses;
using POS.Application.Modules.Inventory.Warehouses.Queries.ListWarehouses;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Inventory;

public partial class MovementPost
{
    private readonly StockMovementFormModel _model = new();
    private IReadOnlyList<WarehouseDto> _warehouses = [];
    private IReadOnlyList<ProductDto> _products = [];
    private IReadOnlyList<string> _errors = [];
    private bool _saving;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    protected override async Task InitializeAsync()
    {
        var warehouses = await Sender.Send(new ListWarehousesQuery(IncludeInactive: false));
        _warehouses = warehouses.Value ?? _warehouses;
        await SearchProductsAsync(string.Empty);
    }

    private async Task SearchProductsAsync(string term)
    {
        var result = await Sender.Send(new SearchProductsQuery { Term = term, PageSize = 20 });
        _products = result.Value?.Items ?? [];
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
            var result = await Sender.Send(_model.ToCommand());
            _errors = result.Errors;
            if (result.IsSuccess)
            {
                Toasts.Success(L["Common.Saved"]);
                Navigation.NavigateTo("inventory/movements");
            }
        }
        finally
        {
            _saving = false;
        }
    }
}
