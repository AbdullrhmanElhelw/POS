using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Delivery.Dispatch;

public partial class DispatchOrdersGrid
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public IReadOnlyList<DispatchOrderDto>? Orders { get; set; }
    [Parameter, EditorRequired] public ISet<int> SelectedIds { get; set; } = new HashSet<int>();
    [Parameter] public IReadOnlyList<string> Errors { get; set; } = [];
    [Parameter] public EventCallback<int> OnToggleOrder { get; set; }
    [Parameter] public EventCallback<int> OnCompleteOrder { get; set; }
}
