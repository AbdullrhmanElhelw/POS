using System.Buffers.Binary;
using System.IO.Compression;

namespace POS.Application.Modules.Printing;

/// <summary>Turns a PNG picture into the 1-bit image a thermal printer prints. Supports 8-bit gray, RGB, palette and alpha PNGs, not interlaced.</summary>
public static class PngRasterizer
{
    private static readonly byte[] Signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    /// <summary>
    /// Decodes the PNG, scales nothing, and makes the width exactly <paramref name="targetWidth"/> (cut or white-padded).
    /// Blank rows at the bottom are dropped so the paper is not wasted. Pixels darker than <paramref name="threshold"/> are black.
    /// </summary>
    public static RasterImage ToRaster(byte[] png, int targetWidth, int threshold = 170)
    {
        var (width, height, gray) = DecodeGray(png);
        var outWidth = (targetWidth + 7) / 8 * 8;
        var perRow = outWidth / 8;

        var lastInk = -1;
        var bits = new byte[height * perRow];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < Math.Min(width, outWidth); x++)
            {
                if (gray[y * width + x] < threshold)
                {
                    bits[y * perRow + x / 8] |= (byte)(0x80 >> (x % 8));
                    lastInk = y;
                }
            }
        }

        var rows = Math.Max(lastInk + 1 + 8, 8);
        rows = Math.Min(rows, height);
        return new RasterImage(outWidth, rows, bits[..(rows * perRow)]);
    }

    public static (int Width, int Height, byte[] Gray) DecodeGray(byte[] png)
    {
        if (png.Length < 33 || !png.AsSpan(0, 8).SequenceEqual(Signature))
        {
            throw new InvalidDataException("Not a PNG file.");
        }

        int width = 0, height = 0, depth = 0, colorType = 0, interlace = 0;
        byte[] palette = [];
        using var data = new MemoryStream();
        var position = 8;
        while (position + 8 <= png.Length)
        {
            var length = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(position, 4));
            var type = System.Text.Encoding.ASCII.GetString(png, position + 4, 4);
            var body = png.AsSpan(position + 8, length);
            switch (type)
            {
                case "IHDR":
                    width = BinaryPrimitives.ReadInt32BigEndian(body[..4]);
                    height = BinaryPrimitives.ReadInt32BigEndian(body[4..8]);
                    depth = body[8];
                    colorType = body[9];
                    interlace = body[12];
                    break;
                case "PLTE":
                    palette = body.ToArray();
                    break;
                case "IDAT":
                    data.Write(body);
                    break;
            }

            position += 12 + length;
            if (type == "IEND")
            {
                break;
            }
        }

        if (depth != 8 || interlace != 0 || width <= 0 || height <= 0)
        {
            throw new InvalidDataException("Unsupported PNG format.");
        }

        var channels = colorType switch { 0 => 1, 2 => 3, 3 => 1, 4 => 2, 6 => 4, _ => throw new InvalidDataException("Unsupported PNG color type.") };
        var stride = width * channels;

        data.Position = 0;
        var raw = new byte[(stride + 1) * height];
        using (var zlib = new ZLibStream(data, CompressionMode.Decompress))
        {
            zlib.ReadExactly(raw);
        }

        var pixels = new byte[stride * height];
        for (var y = 0; y < height; y++)
        {
            var filter = raw[y * (stride + 1)];
            var line = raw.AsSpan(y * (stride + 1) + 1, stride);
            var current = pixels.AsSpan(y * stride, stride);
            var previous = y > 0 ? pixels.AsSpan((y - 1) * stride, stride) : new byte[stride];
            for (var i = 0; i < stride; i++)
            {
                var left = i >= channels ? current[i - channels] : (byte)0;
                var up = previous[i];
                var upLeft = i >= channels ? previous[i - channels] : (byte)0;
                current[i] = (byte)(line[i] + filter switch
                {
                    0 => 0,
                    1 => left,
                    2 => up,
                    3 => (left + up) / 2,
                    4 => Paeth(left, up, upLeft),
                    _ => throw new InvalidDataException("Bad PNG filter."),
                });
            }
        }

        var gray = new byte[width * height];
        for (var p = 0; p < width * height; p++)
        {
            var o = p * channels;
            double value;
            double alpha = 1;
            switch (colorType)
            {
                case 0:
                    value = pixels[o];
                    break;
                case 2:
                    value = Luma(pixels[o], pixels[o + 1], pixels[o + 2]);
                    break;
                case 3:
                    var index = pixels[o] * 3;
                    value = index + 2 < palette.Length ? Luma(palette[index], palette[index + 1], palette[index + 2]) : 255;
                    break;
                case 4:
                    value = pixels[o];
                    alpha = pixels[o + 1] / 255.0;
                    break;
                default:
                    value = Luma(pixels[o], pixels[o + 1], pixels[o + 2]);
                    alpha = pixels[o + 3] / 255.0;
                    break;
            }

            gray[p] = (byte)Math.Round((value * alpha) + (255 * (1 - alpha)));
        }

        return (width, height, gray);
    }

    private static double Luma(byte r, byte g, byte b) => (0.299 * r) + (0.587 * g) + (0.114 * b);

    private static int Paeth(int a, int b, int c)
    {
        var p = a + b - c;
        var pa = Math.Abs(p - a);
        var pb = Math.Abs(p - b);
        var pc = Math.Abs(p - c);
        return pa <= pb && pa <= pc ? a : pb <= pc ? b : c;
    }
}
