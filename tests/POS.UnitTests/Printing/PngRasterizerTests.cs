using System.Buffers.Binary;
using System.IO.Compression;
using POS.Application.Modules.Printing;

namespace POS.UnitTests.Printing;

public class PngRasterizerTests
{
    /// <summary>Builds a small RGB PNG with filter 0 so the decoder can be tested without any imaging library.</summary>
    private static byte[] Png(int width, int height, Func<int, int, byte> gray, int colorType = 2)
    {
        var channels = colorType == 6 ? 4 : 3;
        var raw = new List<byte>();
        for (var y = 0; y < height; y++)
        {
            raw.Add(0);
            for (var x = 0; x < width; x++)
            {
                var g = gray(x, y);
                raw.AddRange(channels == 4 ? [g, g, g, (byte)255] : [g, g, g]);
            }
        }

        using var compressed = new MemoryStream();
        using (var z = new ZLibStream(compressed, CompressionLevel.Fastest, true))
        {
            z.Write(raw.ToArray());
        }

        using var file = new MemoryStream();
        file.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
        Chunk(file, "IHDR", [.. Int(width), .. Int(height), 8, (byte)colorType, 0, 0, 0]);
        Chunk(file, "IDAT", compressed.ToArray());
        Chunk(file, "IEND", []);
        return file.ToArray();
    }

    private static byte[] Int(int value)
    {
        var b = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(b, value);
        return b;
    }

    private static void Chunk(Stream s, string type, byte[] body)
    {
        s.Write(Int(body.Length));
        s.Write(System.Text.Encoding.ASCII.GetBytes(type));
        s.Write(body);
        s.Write(new byte[4]); // CRC is not checked by the decoder
    }

    [Fact]
    public void Dark_pixels_become_black_bits_and_light_pixels_stay_white()
    {
        var png = Png(8, 20, (x, y) => (byte)(y == 2 && x < 4 ? 0 : 255));

        var image = PngRasterizer.ToRaster(png, 8);

        Assert.Equal(8, image.Width);
        Assert.Equal(0b1111_0000, image.Bits[2]);
        Assert.Equal(0, image.Bits[0]);
    }

    [Fact]
    public void Blank_rows_at_the_bottom_are_dropped()
    {
        var png = Png(8, 200, (x, y) => (byte)(y == 5 ? 0 : 255));

        var image = PngRasterizer.ToRaster(png, 8);

        Assert.True(image.Height < 30);
        Assert.True(image.Height > 5);
    }

    [Fact]
    public void Width_is_padded_to_a_multiple_of_eight()
    {
        var png = Png(10, 10, (_, _) => 255);

        var image = PngRasterizer.ToRaster(png, 10);

        Assert.Equal(16, image.Width);
        Assert.Equal(image.Height * 2, image.Bits.Length);
    }

    [Fact]
    public void Rgba_png_is_supported()
    {
        var png = Png(8, 10, (x, y) => (byte)(x == 0 ? 0 : 255), colorType: 6);

        var image = PngRasterizer.ToRaster(png, 8);

        Assert.Equal(0b1000_0000, image.Bits[0]);
    }

    [Fact]
    public void A_file_that_is_not_a_png_is_rejected()
    {
        Assert.Throws<InvalidDataException>(() => PngRasterizer.ToRaster(new byte[100], 8));
    }
}
