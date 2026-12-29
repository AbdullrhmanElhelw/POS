using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Delivery.Dispatch;

public partial class DispatchAssignPanel
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<DeliveryDriverDto> Drivers { get; set; } = [];
    [Parameter] public int DriverId { get; set; }
    [Parameter] public EventCallback<int> DriverIdChanged { get; set; }
    [Parameter] public int SelectedCount { get; set; }
    [Parameter] public decimal SelectedCashTotal { get; set; }
    [Parameter] public decimal SelectedFeesTotal { get; set; }
    [Parameter] public bool Busy { get; set; }
    [Parameter] public DispatchManifestDto? Manifest { get; set; }

    [Parameter] public EventCallback OnClearSelection { get; set; }
    [Parameter] public EventCallback OnDispatch { get; set; }
    [Parameter] public EventCallback OnPrint { get; set; }
    [Parameter] public EventCallback<int> OnCompleteDriver { get; set; }

    private Task OnDriverChanged(ChangeEventArgs e)
    {
        var id = int.TryParse(e.Value?.ToString(), out var parsed) ? parsed : 0;
        return DriverIdChanged.InvokeAsync(id);
    }
}
