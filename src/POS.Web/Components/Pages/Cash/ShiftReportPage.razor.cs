using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Cash;

public partial class ShiftReportPage
{
    [Parameter] public int Id { get; set; }

    [Inject] private IExtendedPosService ExtendedPos { get; set; } = default!;
    [Inject] private POS.Application.Modules.Sales.ISalesSettings SalesSettings { get; set; } = default!;
    [Inject] private IJSRuntime Js { get; set; } = default!;
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private ShiftReportDto? _report;
    private bool _loaded;
    private bool _isDailyMode;

    protected override async Task ParametersChangedAsync()
    {
        _isDailyMode = (await SalesSettings.GetAsync(CancellationToken.None)).WorkMode == POS.Domain.Settings.WorkMode.DailyClose;
        _report = await ExtendedPos.GetShiftReportAsync(Id);
        _loaded = true;
    }

    private async Task PrintAsync() => await Js.InvokeVoidAsync("window.print");
}
