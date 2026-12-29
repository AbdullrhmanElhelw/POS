using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Inventory.Warehouses;
using POS.Application.Modules.Purchasing;

namespace POS.Web.Components.Pages.Purchasing.Components;

public partial class PurchaseReturnHeaderCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<SupplierDto> Suppliers { get; set; } = [];
    [Parameter, EditorRequired] public IReadOnlyList<WarehouseDto> Warehouses { get; set; } = [];
    [Parameter] public int SupplierId { get; set; }
    [Parameter] public EventCallback<int> SupplierIdChanged { get; set; }
    [Parameter] public int WarehouseId { get; set; }
    [Parameter] public EventCallback<int> WarehouseIdChanged { get; set; }
    [Parameter] public string? Reason { get; set; }
    [Parameter] public EventCallback<string?> ReasonChanged { get; set; }

    private Task OnSupplierChanged(ChangeEventArgs e) =>
        int.TryParse(e.Value?.ToString(), out var id) ? SupplierIdChanged.InvokeAsync(id) : Task.CompletedTask;

    private Task OnWarehouseChanged(ChangeEventArgs e) =>
        int.TryParse(e.Value?.ToString(), out var id) ? WarehouseIdChanged.InvokeAsync(id) : Task.CompletedTask;
}
