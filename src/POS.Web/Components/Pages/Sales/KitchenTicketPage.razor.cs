using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Sales;

public partial class KitchenTicketPage
{
    [Parameter] public int OrderId { get; set; }

    [SupplyParameterFromQuery(Name = "autoprint")]
    public int? AutoPrint { get; set; }

    [SupplyParameterFromQuery(Name = "delta")]
    public int? Delta { get; set; }

    [Inject] private IExtendedPosService ExtendedPos { get; set; } = default!;
    [Inject] private IJSRuntime Js { get; set; } = default!;
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private TableOrderDto? _order;
    private bool _loaded;
    private bool _autoPrinted;

    private IReadOnlyList<TableOrderItemInput> PrintableItems
    {
        get
        {
            if (_order is null) return [];
            if (Delta == 1)
            {
                var deltaItems = _order.Items.Where(i => i.LastDeltaQuantity > 0).ToList();
                if (deltaItems.Count > 0) return deltaItems;
            }
            return _order.Items;
        }
    }

    protected override async Task ParametersChangedAsync()
    {
        _order = await ExtendedPos.GetTableOrderByIdAsync(OrderId);
        _loaded = true;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!_autoPrinted && AutoPrint == 1 && _order is not null)
        {
            _autoPrinted = true;
            await PrintAsync();
        }
    }

    private async Task PrintAsync() => await Js.InvokeVoidAsync("window.print");
}
