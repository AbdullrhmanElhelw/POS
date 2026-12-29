using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Delivery.Dispatch;

public partial class DispatchDriverSelector
{
    private string _driverQuery = string.Empty;
    private bool _pickerModalOpen;
    private bool _showOutTab;

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<DeliveryDriverDto> Drivers { get; set; } = [];
    [Parameter] public int SelectedDriverId { get; set; }
    [Parameter] public EventCallback<int> SelectedDriverIdChanged { get; set; }
    [Parameter] public bool Busy { get; set; }
    [Parameter] public EventCallback<int> OnCompleteDriver { get; set; }

    private DeliveryDriverDto? SelectedDriver =>
        SelectedDriverId > 0 ? Drivers.FirstOrDefault(d => d.Id == SelectedDriverId) : null;

    private IEnumerable<DeliveryDriverDto> FilteredDrivers =>
        string.IsNullOrWhiteSpace(_driverQuery)
            ? Drivers
            : Drivers.Where(d => d.Name.Contains(_driverQuery.Trim(), StringComparison.OrdinalIgnoreCase));

    private IReadOnlyList<DeliveryDriverDto> AvailableDrivers => FilteredDrivers.Where(d => d.ActiveOrderCount == 0).ToList();
    private IReadOnlyList<DeliveryDriverDto> OutDrivers => FilteredDrivers.Where(d => d.ActiveOrderCount > 0).ToList();

    private async Task PickFromSearchAsync(int driverId)
    {
        _driverQuery = string.Empty;
        await SelectedDriverIdChanged.InvokeAsync(driverId);
    }

    private async Task PickFromModalAsync(int driverId)
    {
        _pickerModalOpen = false;
        _driverQuery = string.Empty;
        await SelectedDriverIdChanged.InvokeAsync(driverId);
    }

    private static string Initial(string? name) => string.IsNullOrWhiteSpace(name) ? "?" : name.Trim()[..1];
}
