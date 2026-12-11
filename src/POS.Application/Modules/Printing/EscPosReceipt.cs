namespace POS.Application.Modules.Printing;

/// <summary>Turns a <see cref="ReceiptDocument"/> into a complete ESC/POS print job.</summary>
public static class EscPosReceipt
{
    /// <summary>Plain text job. Only ASCII prints, so Arabic text shows as question marks. Use the picture job for Arabic.</summary>
    public static byte[] BuildText(ReceiptDocument document, PrinterConfig config)
    {
        var width = config.Columns;
        var b = new EscPosBuilder().Initialize();
        b.Align(1).Bold(true);
        for (var i = 0; i < document.Header.Count; i++)
        {
            b.Size(i == 0 ? 2 : 1).Line(document.Header[i]);
        }

        b.Size(1).Bold(false).Align(0).Separator(width);
        foreach (var line in document.Info)
        {
            b.Line(line);
        }

        b.Separator(width);
        foreach (var item in document.Items)
        {
            b.Line(item.Name);
            b.Line(EscPosBuilder.TwoColumns($"  {item.Quantity} x {item.UnitPrice}", item.Total, width));
        }

        b.Separator(width);
        foreach (var total in document.Totals)
        {
            b.Bold(total.Strong).Line(EscPosBuilder.TwoColumns(total.Label, total.Value, width));
        }

        b.Bold(false).Separator(width).Align(1);
        foreach (var line in document.Footer)
        {
            b.Line(line);
        }

        return Finish(b, config);
    }

    /// <summary>Picture job: the receipt was drawn as an image, so any language prints exactly as drawn.</summary>
    public static byte[] BuildRaster(RasterImage image, PrinterConfig config) =>
        Finish(new EscPosBuilder().Initialize().Align(1).Raster(image), config);

    private static byte[] Finish(EscPosBuilder builder, PrinterConfig config)
    {
        builder.Feed(4).Cut();
        if (config.KickDrawer)
        {
            builder.KickDrawer();
        }

        return builder.ToArray();
    }
}
