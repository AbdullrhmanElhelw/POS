using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Customers;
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

    [Parameter] public IReadOnlyList<CustomerDto> Customers { get; set; } = [];
    [Parameter] public int CustomerId { get; set; }
    [Parameter] public IReadOnlyList<DeliveryZoneDto> Zones { get; set; } = [];
    [Parameter] public int DeliveryZoneId { get; set; }
    [Parameter] public string? DeliveryAddress { get; set; }
    [Parameter] public EventCallback OnOpenDeliveryModal { get; set; }

    [Parameter, EditorRequired] public Func<decimal, string> FormatMoney { get; set; } = default!;
}
