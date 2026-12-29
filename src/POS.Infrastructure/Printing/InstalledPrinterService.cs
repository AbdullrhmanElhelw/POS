using POS.Application.Modules.Printing;

namespace POS.Infrastructure.Printing;

internal sealed class InstalledPrinterService : IInstalledPrinterService
{
    public IReadOnlyList<string> GetInstalledPrinters() => WindowsRawPrinter.GetInstalledPrinters();
}
