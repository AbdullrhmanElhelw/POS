namespace POS.Application.Modules.Printing;

/// <summary>Lists printers installed on the host operating system (for Windows direct printing setup).</summary>
public interface IInstalledPrinterService
{
    IReadOnlyList<string> GetInstalledPrinters();
}
