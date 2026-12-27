using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Sales.Tables;

public partial class TableCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public RestaurantTableDto Table { get; set; } = default!;
    [Parameter] public bool CanManage { get; set; }
    [Parameter] public EventCallback<RestaurantTableDto> OnEdit { get; set; }

    private bool IsOccupied => Table.OpenOrderId is not null;
}
