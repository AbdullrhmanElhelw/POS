namespace POS.Application.Modules.Printing;

/// <summary>Draws a receipt as a picture so Arabic letters print correctly on any printer.</summary>
public interface IReceiptImageRenderer
{
    RasterImage Render(ReceiptDocument document, PrinterConfig config);
}
