using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;
using POS.Domain.Sales;

namespace POS.Web.Components.Pages.Sales.PosComponents;

public partial class PosOrderContext
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public OrderType OrderType { get; set; }
    [Parameter] public EventCallback<OrderType> OnOrderTypeChange { get; set; }

    [Parameter] public RestaurantTableDto? SelectedTable { get; set; }
    [Parameter] public EventCallback OnOpenTablePicker { get; set; }

    [Parameter] public IReadOnlyList<DeliveryZoneDto> Zones { get; set; } = [];
    [Parameter] public int DeliveryZoneId { get; set; }
    [Parameter] public EventCallback<int> DeliveryZoneIdChanged { get; set; }

    [Parameter] public string? DeliveryAddress { get; set; }
    [Parameter] public EventCallback<string?> DeliveryAddressChanged { get; set; }

    [Parameter, EditorRequired] public Func<decimal, string> FormatMoney { get; set; } = default!;

    private Task OnZoneChanged(ChangeEventArgs e)
    {
        var id = int.TryParse(e.Value?.ToString(), out var parsed) ? parsed : 0;
        return DeliveryZoneIdChanged.InvokeAsync(id);
    }

    private Task OnAddressInput(ChangeEventArgs e) => DeliveryAddressChanged.InvokeAsync(e.Value?.ToString());
}
