using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Printing;
using POS.Domain.Settings;

namespace POS.Web.Components.Pages.Settings.Printers;

public partial class KitchenPrinterModal
{
    private IReadOnlyList<string> _installedPrinters = [];

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;
    [Inject] private IInstalledPrinterService InstalledPrinters { get; set; } = default!;

    [Parameter] public bool IsEdit { get; set; }
    [Parameter] public string Name { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> NameChanged { get; set; }
    [Parameter] public PrinterMode Mode { get; set; } = PrinterMode.Windows;
    [Parameter] public EventCallback<PrinterMode> ModeChanged { get; set; }
    [Parameter] public string Target { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> TargetChanged { get; set; }
    [Parameter] public int PaperMm { get; set; } = 80;
    [Parameter] public EventCallback<int> PaperMmChanged { get; set; }
    [Parameter] public bool IsActive { get; set; } = true;
    [Parameter] public EventCallback<bool> IsActiveChanged { get; set; }
    [Parameter] public bool Saving { get; set; }
    [Parameter] public EventCallback OnSave { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    protected override void OnInitialized() => RefreshPrinters();

    private void RefreshPrinters() => _installedPrinters = InstalledPrinters.GetInstalledPrinters();

    private Task OnModeChanged(ChangeEventArgs e) =>
        Enum.TryParse<PrinterMode>(e.Value?.ToString(), out var mode) ? ModeChanged.InvokeAsync(mode) : Task.CompletedTask;

    private Task OnPaperChanged(ChangeEventArgs e) =>
        int.TryParse(e.Value?.ToString(), out var mm) ? PaperMmChanged.InvokeAsync(mm) : Task.CompletedTask;
}
