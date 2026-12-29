using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Products;
using POS.Application.Modules.Catalog.Products.Queries.SearchProducts;
using POS.Application.Modules.Inventory.Warehouses;
using POS.Application.Modules.Inventory.Warehouses.Queries.ListWarehouses;
using POS.Application.Modules.Purchasing;
using POS.Application.Modules.Purchasing.Orders.Commands.CreatePurchaseOrder;
using POS.Application.Modules.Purchasing.Suppliers.Queries.SearchSuppliers;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Purchasing;

public partial class PurchaseCreate
{
    private readonly List<PurchaseLineModel> _lines = [];
    private IReadOnlyList<SupplierDto> _suppliers = [];
    private IReadOnlyList<WarehouseDto> _warehouses = [];
    private IReadOnlyList<ProductDto> _products = [];
    private IReadOnlyList<string> _errors = [];

    private int _supplierId;
    private int _warehouseId;
    private string? _notes;
    private int _pickedProductId;
    private decimal _quantity = 1;
    private decimal _unitCost;
    private bool _saving;
    private bool _inPacks;

    private ProductDto? Picked => _products.FirstOrDefault(p => p.Id == _pickedProductId);

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    protected override async Task InitializeAsync()
    {
        var suppliers = await Sender.Send(new SearchSuppliersQuery { PageSize = SearchSuppliersQuery.MaxPageSize });
        _suppliers = suppliers.Value?.Items ?? [];

        var warehouses = await Sender.Send(new ListWarehousesQuery(IncludeInactive: false));
        _warehouses = warehouses.Value ?? [];

        await SearchProductsAsync(string.Empty);
    }

    private async Task SearchProductsAsync(string term)
    {
        var result = await Sender.Send(new SearchProductsQuery { Term = term, PageSize = 20 });
        _products = result.Value?.Items ?? [];
    }

    private async Task QuickScanAsync(string term)
    {
        var result = await Sender.Send(new SearchProductsQuery { Term = term, PageSize = 10 });
        var matches = result.Value?.Items ?? [];
        var match = matches.FirstOrDefault(p =>
                string.Equals(p.Barcode, term, StringComparison.OrdinalIgnoreCase)
                || string.Equals(p.Sku, term, StringComparison.OrdinalIgnoreCase))
            ?? (matches.Count == 1 ? matches[0] : matches.FirstOrDefault());

        if (match is null)
        {
            Toasts.Error(L["Pos.NoProducts"]);
            return;
        }

        _products = matches;
        _pickedProductId = match.Id;
        _unitCost = match.PurchaseCost;
        _quantity = 1;
        AddLine();
    }

    private void OnProductPicked(int productId)
    {
        _pickedProductId = productId;
        var product = _products.FirstOrDefault(p => p.Id == productId);
        if (product is not null)
        {
            _unitCost = product.PurchaseCost;
        }
    }

    private void AddLine()
    {
        var product = _products.FirstOrDefault(p => p.Id == _pickedProductId);
        if (product is null || _quantity <= 0)
        {
            return;
        }

        // Quantity and cost typed per pack are converted to the base unit the stock is kept in.
        var quantity = _quantity;
        var unitCost = _unitCost;
        if (_inPacks && product.PackSize > 1)
        {
            quantity = _quantity * product.PackSize;
            unitCost = Math.Round(_unitCost / product.PackSize, 4);
        }

        var existing = _lines.FirstOrDefault(l => l.ProductId == product.Id);
        if (existing is not null)
        {
            existing.Quantity += quantity;
            existing.UnitCost = unitCost;
        }
        else
        {
            _lines.Add(new PurchaseLineModel
            {
                ProductId = product.Id, ProductName = product.Name, Sku = product.Sku, Quantity = quantity, UnitCost = unitCost,
            });
        }

        _pickedProductId = 0;
        _inPacks = false;
        _quantity = 1;
        _unitCost = 0;
    }

    private void RemoveLine(PurchaseLineModel line) => _lines.Remove(line);

    private async Task SaveAsync()
    {
        if (_saving)
        {
            return;
        }

        _saving = true;
        try
        {
            var result = await Sender.Send(new CreatePurchaseOrderCommand
            {
                SupplierId = _supplierId,
                WarehouseId = _warehouseId,
                Notes = _notes,
                Lines = _lines.Select(l => new PurchaseOrderLineInput(l.ProductId, l.Quantity, l.UnitCost)).ToList(),
            });

            _errors = result.Errors;
            if (result.IsSuccess)
            {
                Toasts.Success(L["Common.Saved"]);
                Navigation.NavigateTo($"purchases/{result.Value}");
            }
        }
        finally
        {
            _saving = false;
        }
    }
}
