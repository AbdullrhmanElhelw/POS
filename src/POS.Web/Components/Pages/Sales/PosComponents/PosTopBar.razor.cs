using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Customers;
using POS.Application.Modules.Inventory.Warehouses;
using POS.Domain.Settings;

namespace POS.Web.Components.Pages.Sales.PosComponents;

public partial class PosTopBar
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [CascadingParameter(Name = "PosToggleSidebar")]
    public Action? ToggleSidebar { get; set; }

    [Parameter] public string? Logo { get; set; }
    [Parameter] public string BusinessName { get; set; } = string.Empty;
    [Parameter] public string Term { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> TermChanged { get; set; }
    [Parameter] public EventCallback<KeyboardEventArgs> OnSearchKeyDown { get; set; }

    [Parameter] public IReadOnlyList<WarehouseDto> Warehouses { get; set; } = [];
    [Parameter] public int WarehouseId { get; set; }
    [Parameter] public EventCallback<int> OnWarehouseChange { get; set; }

    [Parameter] public IReadOnlyList<CustomerDto> Customers { get; set; } = [];
    [Parameter] public int CustomerId { get; set; }
    [Parameter] public EventCallback<ChangeEventArgs> OnCustomerChanged { get; set; }

    [Parameter] public string RegisterName { get; set; } = string.Empty;
    [Parameter] public string CashierName { get; set; } = string.Empty;
    [Parameter] public string CashierInitial { get; set; } = "?";
    [Parameter] public WorkMode WorkMode { get; set; } = WorkMode.Shifts;
    [Parameter] public DateOnly BusinessDate { get; set; }
    [Parameter] public EventCallback OnEndBusinessDay { get; set; }

    private Task OnTermInput(ChangeEventArgs e) => TermChanged.InvokeAsync(e.Value?.ToString() ?? string.Empty);

    private Task OnWarehouseChanged(ChangeEventArgs e)
    {
        var id = int.TryParse(e.Value?.ToString(), out var parsed) ? parsed : 0;
        return OnWarehouseChange.InvokeAsync(id);
    }
}
