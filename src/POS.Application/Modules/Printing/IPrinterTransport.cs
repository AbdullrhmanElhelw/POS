namespace POS.Application.Modules.Printing;

/// <summary>Sends raw printer bytes to the printer. Throws <see cref="PrinterException"/> when it cannot.</summary>
public interface IPrinterTransport
{
    Task SendAsync(PrinterConfig config, byte[] data, CancellationToken cancellationToken);
}
