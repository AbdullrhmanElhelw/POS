using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Delivery.Zones;

public partial class ZonesTable
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<DeliveryZoneDto> Zones { get; set; } = [];
    [Parameter] public bool CanManage { get; set; }
    [Parameter] public EventCallback<DeliveryZoneDto> OnEdit { get; set; }
    [Parameter] public EventCallback<DeliveryZoneDto> OnDelete { get; set; }
}
