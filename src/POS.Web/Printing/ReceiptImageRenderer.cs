using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using POS.Application.Modules.Printing;

namespace POS.Web.Printing;

/// <summary>Draws the receipt with QuestPDF (which shapes Arabic correctly), exports it as a PNG at the printer's 203 dpi and converts it to dots.</summary>
public sealed class ReceiptImageRenderer : IReceiptImageRenderer
{
    private const float Dpi = 203f;
    private static readonly string[] Fonts = ["Noto Sans Arabic", "DejaVu Sans"];

    static ReceiptImageRenderer() => QuestPDF.Settings.License = LicenseType.Community;

    public RasterImage Render(ReceiptDocument receipt, PrinterConfig config)
    {
        var widthPoints = config.Dots / Dpi * 72f;
        var document = Document.Create(container => container.Page(page =>
        {
            page.ContinuousSize(widthPoints);
            page.Margin(0);
            page.DefaultTextStyle(x => x.FontFamily(Fonts).FontSize(config.PaperMm == 58 ? 8 : 9));
            if (receipt.RightToLeft)
            {
                page.ContentFromRightToLeft();
            }

            page.Content().Column(column =>
            {
                column.Spacing(2);
                for (var i = 0; i < receipt.Header.Count; i++)
                {
                    var text = column.Item().AlignCenter().Text(receipt.Header[i]);
                    if (i == 0)
                    {
                        text.FontSize(config.PaperMm == 58 ? 12 : 15).Bold();
                    }
                }

                column.Item().PaddingVertical(3).LineHorizontal(1);
                foreach (var line in receipt.Info)
                {
                    column.Item().Text(line);
                }

                column.Item().PaddingVertical(3).LineHorizontal(1);
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(4);
                        c.RelativeColumn(1.3f);
                        c.RelativeColumn(1.8f);
                        c.RelativeColumn(2);
                    });
                    foreach (var title in receipt.ItemHeaders)
                    {
                        table.Cell().BorderBottom(1).PaddingBottom(2).Text(title).Bold();
                    }

                    foreach (var item in receipt.Items)
                    {
                        table.Cell().PaddingVertical(2).Text(item.Name);
                        table.Cell().PaddingVertical(2).Text(item.Quantity);
                        table.Cell().PaddingVertical(2).Text(item.UnitPrice);
                        table.Cell().PaddingVertical(2).Text(item.Total);
                    }
                });

                column.Item().PaddingVertical(3).LineHorizontal(1);
                foreach (var total in receipt.Totals)
                {
                    column.Item().Row(row =>
                    {
                        var label = row.RelativeItem().Text(total.Label);
                        var value = row.AutoItem().Text(total.Value);
                        if (total.Strong)
                        {
                            label.Bold().FontSize(config.PaperMm == 58 ? 10 : 12);
                            value.Bold().FontSize(config.PaperMm == 58 ? 10 : 12);
                        }
                    });
                }

                column.Item().PaddingVertical(3).LineHorizontal(1);
                foreach (var line in receipt.Footer)
                {
                    column.Item().AlignCenter().Text(line);
                }
            });
        }));

        var pages = document.GenerateImages(new ImageGenerationSettings { ImageFormat = ImageFormat.Png, RasterDpi = (int)Dpi }).ToList();
        if (pages.Count == 0)
        {
            throw new PrinterException(PrinterException.RenderFailed);
        }

        return PngRasterizer.ToRaster(pages[0], config.Dots);
    }
}
