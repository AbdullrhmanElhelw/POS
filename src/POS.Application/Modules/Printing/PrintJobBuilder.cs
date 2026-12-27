using POS.Application.Modules.Settings;

namespace POS.Application.Modules.Printing;

public static class PrintJobBuilder
{
    /// <summary>Returns null when the settings do not select a real printer.</summary>
    public static PrinterConfig? ConfigFrom(BusinessSettingsDto settings) =>
        settings.PrinterMode == POS.Domain.Settings.PrinterMode.Browser || string.IsNullOrWhiteSpace(settings.PrinterTarget)
            ? null
            : new PrinterConfig(settings.PrinterMode, settings.PrinterTarget, settings.PrinterPaperMm, settings.PrinterRaster, settings.KickDrawer);

    public static PrinterConfig? KitchenConfigFrom(BusinessSettingsDto settings) =>
        settings.KitchenPrinterMode == POS.Domain.Settings.PrinterMode.Browser || string.IsNullOrWhiteSpace(settings.KitchenPrinterTarget)
            ? null
            : new PrinterConfig(settings.KitchenPrinterMode, settings.KitchenPrinterTarget, settings.PrinterPaperMm, settings.PrinterRaster, false);

    public static byte[] Build(ReceiptDocument document, PrinterConfig config, IReceiptImageRenderer renderer)
    {
        if (!config.Raster)
        {
            return EscPosReceipt.BuildText(document, config);
        }

        try
        {
            return EscPosReceipt.BuildRaster(renderer.Render(document, config), config);
        }
        catch (Exception ex) when (ex is not PrinterException)
        {
            throw new PrinterException(PrinterException.RenderFailed, ex);
        }
    }
}
