namespace POS.Application.Modules.Printing;

/// <summary>A black and white picture. Bits are packed 8 per byte, row by row, 1 = black. Width is a multiple of 8.</summary>
public sealed record RasterImage(int Width, int Height, byte[] Bits)
{
    public int BytesPerRow => Width / 8;
}
