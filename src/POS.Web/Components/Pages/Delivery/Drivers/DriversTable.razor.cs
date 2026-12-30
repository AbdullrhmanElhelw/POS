using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Delivery.Drivers;

public partial class DriversTable
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<DeliveryDriverDto> Drivers { get; set; } = [];
    [Parameter] public bool CanManage { get; set; }
    [Parameter] public EventCallback<DeliveryDriverDto> OnEdit { get; set; }
    [Parameter] public EventCallback<DeliveryDriverDto> OnDelete { get; set; }
}
