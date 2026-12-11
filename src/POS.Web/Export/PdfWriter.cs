using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace POS.Web.Export;

/// <summary>Writes a simple landscape A4 table. Arabic needs a font that has Arabic letters, so Noto Sans Arabic and DejaVu Sans ship with the app (Export/Fonts) and come first.</summary>
public static class PdfWriter
{
    private static readonly string[] Fonts = ["Noto Sans Arabic", "DejaVu Sans"];

    static PdfWriter() => QuestPDF.Settings.License = LicenseType.Community;

    public static byte[] Write(TableExport table, bool rightToLeft, string footer, int decimals = 2)
    {
        var document = Document.Create(container => container.Page(page =>
        {
            page.Size(PageSizes.A4.Landscape());
            page.Margin(24);
            page.DefaultTextStyle(x => x.FontFamily(Fonts).FontSize(9));
            if (rightToLeft)
            {
                page.ContentFromRightToLeft();
            }

            page.Header().PaddingBottom(8).Text(table.Title).FontSize(16).Bold().FontColor(Colors.Indigo.Darken2);

            page.Content().Table(grid =>
            {
                grid.ColumnsDefinition(columns =>
                {
                    foreach (var _ in table.Headers)
                    {
                        columns.RelativeColumn();
                    }
                });

                grid.Header(header =>
                {
                    foreach (var title in table.Headers)
                    {
                        header.Cell().Background(Colors.Indigo.Lighten4).Padding(4).Text(title).Bold();
                    }
                });

                foreach (var row in table.Rows)
                {
                    foreach (var cell in row)
                    {
                        grid.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(Format(cell, decimals));
                    }
                }
            });

            page.Footer().AlignCenter().Text(text =>
            {
                text.Span(footer + "  ").FontColor(Colors.Grey.Darken1);
                text.CurrentPageNumber();
                text.Span(" / ");
                text.TotalPages();
            });
        }));

        return document.GeneratePdf();
    }

    private static string Format(object? value, int decimals) => value switch
    {
        null => string.Empty,
        decimal d => d.ToString("N" + decimals, CultureInfo.CurrentCulture),
        DateTime date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty,
    };
}
