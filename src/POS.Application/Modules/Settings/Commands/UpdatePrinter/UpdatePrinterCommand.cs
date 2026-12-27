using POS.Application.Common.Messaging;
using POS.Domain.Identity;
using POS.Domain.Settings;

namespace POS.Application.Modules.Settings.Commands.UpdatePrinter;

public sealed record UpdatePrinterCommand(
    PrinterMode Mode,
    string? Target,
    int PaperMm,
    bool PrintAfterSale,
    bool KickDrawer,
    bool Raster,
    PrinterMode KitchenMode = PrinterMode.Browser,
    string? KitchenTarget = null)
    : ICommand, IRequirePermission
{
    public string Permission => Permissions.SettingsManage;
}
