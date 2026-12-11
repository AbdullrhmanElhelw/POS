using System.Text;

namespace POS.Application.Modules.Printing;

/// <summary>Builds ESC/POS bytes, the command language almost every receipt printer understands.</summary>
public sealed class EscPosBuilder
{
    private const byte Esc = 0x1B;
    private const byte Gs = 0x1D;
    private const int BandRows = 128;

    private readonly List<byte> _bytes = [];

    public EscPosBuilder Initialize() => Add(Esc, (byte)'@');

    public EscPosBuilder Align(int alignment) => Add(Esc, (byte)'a', (byte)Math.Clamp(alignment, 0, 2));

    public EscPosBuilder Bold(bool on) => Add(Esc, (byte)'E', (byte)(on ? 1 : 0));

    /// <summary>Text size multiplier, 1 to 4 for both width and height.</summary>
    public EscPosBuilder Size(int multiplier)
    {
        var n = Math.Clamp(multiplier, 1, 4) - 1;
        return Add(Gs, (byte)'!', (byte)((n << 4) | n));
    }

    /// <summary>Writes one line of text. Characters outside ASCII become "?", because their code page differs between printers.</summary>
    public EscPosBuilder Line(string text)
    {
        _bytes.AddRange(Ascii(text));
        _bytes.Add(0x0A);
        return this;
    }

    public EscPosBuilder Separator(int columns, char c = '-') => Line(new string(c, columns));

    public EscPosBuilder Feed(int lines) => Add(Esc, (byte)'d', (byte)Math.Clamp(lines, 0, 255));

    /// <summary>Cuts the paper after feeding it a little (partial cut). Printers without a cutter ignore it.</summary>
    public EscPosBuilder Cut() => Add(Gs, (byte)'V', 66, 3);

    /// <summary>Opens the cash drawer wired to the printer's drawer port (pin 2).</summary>
    public EscPosBuilder KickDrawer() => Add(Esc, (byte)'p', 0, 25, 250);

    /// <summary>Prints a black and white picture with GS v 0, in bands so small printer buffers do not overflow.</summary>
    public EscPosBuilder Raster(RasterImage image)
    {
        var perRow = image.BytesPerRow;
        for (var top = 0; top < image.Height; top += BandRows)
        {
            var rows = Math.Min(BandRows, image.Height - top);
            Add(Gs, (byte)'v', (byte)'0', 0, (byte)(perRow & 0xFF), (byte)(perRow >> 8), (byte)(rows & 0xFF), (byte)(rows >> 8));
            _bytes.AddRange(image.Bits.AsSpan(top * perRow, rows * perRow).ToArray());
        }

        return this;
    }

    public byte[] ToArray() => [.. _bytes];

    /// <summary>Pads or cuts <paramref name="left"/> and <paramref name="right"/> into one line of exactly <paramref name="columns"/> characters.</summary>
    public static string TwoColumns(string left, string right, int columns)
    {
        right ??= string.Empty;
        var room = columns - right.Length - 1;
        if (room < 1)
        {
            return right.Length > columns ? right[..columns] : right.PadLeft(columns);
        }

        left ??= string.Empty;
        if (left.Length > room)
        {
            left = left[..room];
        }

        return left.PadRight(columns - right.Length) + right;
    }

    private static byte[] Ascii(string text)
    {
        var builder = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            builder.Append(c is >= ' ' and <= '~' ? c : '?');
        }

        return Encoding.ASCII.GetBytes(builder.ToString());
    }

    private EscPosBuilder Add(params byte[] bytes)
    {
        _bytes.AddRange(bytes);
        return this;
    }
}
