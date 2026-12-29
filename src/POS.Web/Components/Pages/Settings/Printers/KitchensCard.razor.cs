using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups;
using POS.Application.Modules.Printing;

namespace POS.Web.Components.Pages.Settings.Printers;

public partial class KitchensCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<KitchenDto> Kitchens { get; set; } = [];
    [Parameter, EditorRequired] public IReadOnlyList<LookupItem> Categories { get; set; } = [];
    [Parameter] public EventCallback OnNewKitchen { get; set; }
    [Parameter] public EventCallback<KitchenDto> OnEditKitchen { get; set; }
    [Parameter] public EventCallback<KitchenDto> OnDeleteKitchen { get; set; }
}
