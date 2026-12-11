using POS.Web.Endpoints;

namespace POS.Web.Export;

/// <summary>Turns a table into the HTTP file response for the requested format.</summary>
public static class ExportResults
{
    public static IResult File(TableExport table, ExportFormat format, string fileBase, bool rightToLeft, string footer, int decimals = 2) => format switch
    {
        ExportFormat.Xlsx => Results.File(
            XlsxWriter.Write(table, rightToLeft, decimals),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"{fileBase}.xlsx"),
        ExportFormat.Pdf => Results.File(PdfWriter.Write(table, rightToLeft, footer, decimals), "application/pdf", $"{fileBase}.pdf"),
        _ => Results.File(ToCsv(table), "text/csv", $"{fileBase}.csv"),
    };

    private static byte[] ToCsv(TableExport table)
    {
        var csv = new CsvDocument().Row(table.Headers.Cast<object?>().ToArray());
        foreach (var row in table.Rows)
        {
            csv.Row(row.ToArray());
        }

        return csv.ToBytes();
    }
}
