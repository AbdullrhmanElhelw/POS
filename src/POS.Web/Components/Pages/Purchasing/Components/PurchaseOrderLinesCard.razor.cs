using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Products;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Purchasing.Components;

public partial class PurchaseOrderLinesCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<ProductDto> Products { get; set; } = [];
    [Parameter, EditorRequired] public IReadOnlyList<PurchaseLineModel> Lines { get; set; } = [];
    [Parameter] public ProductDto? Picked { get; set; }
    [Parameter] public int PickedProductId { get; set; }
    [Parameter] public EventCallback<int> PickedProductIdChanged { get; set; }
    [Parameter] public decimal Quantity { get; set; }
    [Parameter] public EventCallback<decimal> QuantityChanged { get; set; }
    [Parameter] public decimal UnitCost { get; set; }
    [Parameter] public EventCallback<decimal> UnitCostChanged { get; set; }
    [Parameter] public bool InPacks { get; set; }
    [Parameter] public EventCallback<bool> InPacksChanged { get; set; }
    [Parameter] public Func<string, Task> OnSearchProducts { get; set; } = _ => Task.CompletedTask;
    [Parameter] public EventCallback<string> OnQuickScan { get; set; }
    [Parameter] public EventCallback OnAddLine { get; set; }
    [Parameter] public EventCallback<PurchaseLineModel> OnRemoveLine { get; set; }

    private Task OnQuantityChanged(ChangeEventArgs e) =>
        decimal.TryParse(e.Value?.ToString(), out var value) ? QuantityChanged.InvokeAsync(value) : Task.CompletedTask;

    private Task OnUnitCostChanged(ChangeEventArgs e) =>
        decimal.TryParse(e.Value?.ToString(), out var value) ? UnitCostChanged.InvokeAsync(value) : Task.CompletedTask;

    private Task OnInPacksChanged(ChangeEventArgs e) =>
        InPacksChanged.InvokeAsync(e.Value is bool b && b);
}
