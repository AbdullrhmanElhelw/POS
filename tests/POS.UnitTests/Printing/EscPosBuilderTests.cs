using POS.Application.Modules.Printing;

namespace POS.UnitTests.Printing;

public class EscPosBuilderTests
{
    [Fact]
    public void Initialize_sends_ESC_at()
    {
        Assert.Equal(new byte[] { 0x1B, 0x40 }, new EscPosBuilder().Initialize().ToArray());
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(9, 2)]
    public void Align_is_clamped_to_left_center_right(int input, int expected)
    {
        Assert.Equal(new byte[] { 0x1B, 0x61, (byte)expected }, new EscPosBuilder().Align(input).ToArray());
    }

    [Fact]
    public void Bold_toggles_with_ESC_E()
    {
        Assert.Equal(new byte[] { 0x1B, 0x45, 1, 0x1B, 0x45, 0 }, new EscPosBuilder().Bold(true).Bold(false).ToArray());
    }

    [Theory]
    [InlineData(1, 0x00)]
    [InlineData(2, 0x11)]
    [InlineData(4, 0x33)]
    [InlineData(10, 0x33)]
    public void Size_sets_width_and_height_together(int multiplier, int expected)
    {
        Assert.Equal(new byte[] { 0x1D, 0x21, (byte)expected }, new EscPosBuilder().Size(multiplier).ToArray());
    }

    [Fact]
    public void Line_ends_with_a_line_feed()
    {
        var bytes = new EscPosBuilder().Line("Hi").ToArray();

        Assert.Equal(new byte[] { (byte)'H', (byte)'i', 0x0A }, bytes);
    }

    [Fact]
    public void Characters_outside_ascii_become_question_marks()
    {
        var bytes = new EscPosBuilder().Line("a\u0639b").ToArray();

        Assert.Equal(new byte[] { (byte)'a', (byte)'?', (byte)'b', 0x0A }, bytes);
    }

    [Fact]
    public void Cut_feed_and_drawer_commands_are_correct()
    {
        var b = new EscPosBuilder();
        b.Feed(3).Cut().KickDrawer();

        Assert.Equal(new byte[] { 0x1B, 0x64, 3, 0x1D, 0x56, 66, 3, 0x1B, 0x70, 0, 25, 250 }, b.ToArray());
    }

    [Fact]
    public void Raster_writes_a_GS_v_0_header_with_width_in_bytes_and_height()
    {
        var image = new RasterImage(16, 2, [1, 2, 3, 4]);

        var bytes = new EscPosBuilder().Raster(image).ToArray();

        Assert.Equal(new byte[] { 0x1D, 0x76, 0x30, 0, 2, 0, 2, 0, 1, 2, 3, 4 }, bytes);
    }

    [Fact]
    public void A_tall_raster_is_split_into_bands_of_128_rows()
    {
        var image = new RasterImage(8, 300, new byte[300]);

        var bytes = new EscPosBuilder().Raster(image).ToArray();

        // 3 bands: 128 + 128 + 44 rows, each with an 8-byte header.
        Assert.Equal(300 + (3 * 8), bytes.Length);
        Assert.Equal(128, bytes[6]);
        Assert.Equal(44, bytes[(2 * (8 + 128)) + 6]);
    }

    [Fact]
    public void Two_columns_fill_the_line_exactly()
    {
        var line = EscPosBuilder.TwoColumns("Milk", "12.00", 20);

        Assert.Equal(20, line.Length);
        Assert.StartsWith("Milk", line);
        Assert.EndsWith("12.00", line);
    }

    [Fact]
    public void Two_columns_cut_a_long_name_and_keep_the_price()
    {
        var line = EscPosBuilder.TwoColumns("A very very long product name", "99.50", 20);

        Assert.Equal(20, line.Length);
        Assert.EndsWith("99.50", line);
    }
}
