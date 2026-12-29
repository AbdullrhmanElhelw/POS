using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Printing;
using POS.Domain.Settings;

namespace POS.Web.Components.Pages.Settings.Components;

public partial class SettingsPrintersCard
{
    private IReadOnlyList<string> _installedPrinters = [];

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;
    [Inject] private IInstalledPrinterService InstalledPrinters { get; set; } = default!;

    [Parameter] public PrinterMode PrinterMode { get; set; }
    [Parameter] public EventCallback<PrinterMode> PrinterModeChanged { get; set; }
    [Parameter] public string? PrinterTarget { get; set; }
    [Parameter] public EventCallback<string?> PrinterTargetChanged { get; set; }
    [Parameter] public string? TargetHint { get; set; }
    [Parameter] public int PaperMm { get; set; } = 80;
    [Parameter] public EventCallback<int> PaperMmChanged { get; set; }
    [Parameter] public bool PrinterRaster { get; set; }
    [Parameter] public EventCallback<bool> PrinterRasterChanged { get; set; }
    [Parameter] public bool PrintAfterSale { get; set; }
    [Parameter] public EventCallback<bool> PrintAfterSaleChanged { get; set; }
    [Parameter] public bool KickDrawer { get; set; }
    [Parameter] public EventCallback<bool> KickDrawerChanged { get; set; }
    [Parameter] public PrinterMode KitchenPrinterMode { get; set; }
    [Parameter] public EventCallback<PrinterMode> KitchenPrinterModeChanged { get; set; }
    [Parameter] public string? KitchenPrinterTarget { get; set; }
    [Parameter] public EventCallback<string?> KitchenPrinterTargetChanged { get; set; }
    [Parameter] public bool Testing { get; set; }
    [Parameter] public string? TestResult { get; set; }
    [Parameter] public bool TestOk { get; set; }
    [Parameter] public EventCallback OnTestPrint { get; set; }

    protected override void OnInitialized() => RefreshPrinters();

    private void RefreshPrinters() => _installedPrinters = InstalledPrinters.GetInstalledPrinters();

    private Task OnPrinterModeChanged(ChangeEventArgs e) =>
        Enum.TryParse<PrinterMode>(e.Value?.ToString(), out var mode)
            ? PrinterModeChanged.InvokeAsync(mode)
            : Task.CompletedTask;

    private Task OnKitchenModeChanged(ChangeEventArgs e) =>
        Enum.TryParse<PrinterMode>(e.Value?.ToString(), out var mode)
            ? KitchenPrinterModeChanged.InvokeAsync(mode)
            : Task.CompletedTask;

    private Task OnPaperMmChanged(ChangeEventArgs e) =>
        int.TryParse(e.Value?.ToString(), out var mm)
            ? PaperMmChanged.InvokeAsync(mm)
            : Task.CompletedTask;
}
