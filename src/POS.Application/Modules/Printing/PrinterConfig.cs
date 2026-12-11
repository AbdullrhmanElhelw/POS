using POS.Domain.Settings;

namespace POS.Application.Modules.Printing;

/// <summary>Where and how to print, taken from the business settings.</summary>
public sealed record PrinterConfig(PrinterMode Mode, string Target, int PaperMm, bool Raster, bool KickDrawer)
{
    /// <summary>Characters per line in the printer's standard font.</summary>
    public int Columns => PaperMm == 58 ? 32 : 48;

    /// <summary>Printable width in dots at 203 dpi (72 mm and 48 mm of the roll).</summary>
    public int Dots => PaperMm == 58 ? 384 : 576;
}
