using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Printing;
using POS.Web.Configuration;

namespace POS.Web.Components.Pages.Admin.Server;

public partial class TerminalPrinterCard
{
    private IReadOnlyList<string> _installedPrinters = [];

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;
    [Inject] private IInstalledPrinterService InstalledPrinters { get; set; } = default!;

    [Parameter, EditorRequired] public ServerConnectionOptions Options { get; set; } = new();

    protected override void OnInitialized() => RefreshPrinters();

    private void RefreshPrinters() => _installedPrinters = InstalledPrinters.GetInstalledPrinters();
}
