using ClosedXML.Excel;

namespace POS.Web.Export;

public static class XlsxWriter
{
    public static byte[] Write(TableExport table, bool rightToLeft, int decimals = 2)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add(SheetName(table.Title));
        sheet.RightToLeft = rightToLeft;

        for (var c = 0; c < table.Headers.Count; c++)
        {
            var cell = sheet.Cell(1, c + 1);
            cell.Value = table.Headers[c];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#E0E7FF");
        }

        for (var r = 0; r < table.Rows.Count; r++)
        {
            for (var c = 0; c < table.Rows[r].Count; c++)
            {
                var cell = sheet.Cell(r + 2, c + 1);
                switch (table.Rows[r][c])
                {
                    case null:
                        break;
                    case decimal d:
                        cell.Value = d;
                        cell.Style.NumberFormat.Format = decimals == 0 ? "#,##0" : "#,##0." + new string('0', decimals);
                        break;
                    case int i:
                        cell.Value = i;
                        break;
                    case DateTime date:
                        cell.Value = date;
                        cell.Style.DateFormat.Format = "yyyy-mm-dd";
                        break;
                    case var other:
                        cell.Value = other.ToString() ?? string.Empty;
                        break;
                }
            }
        }

        sheet.SheetView.FreezeRows(1);
        sheet.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static string SheetName(string title)
    {
        var cleaned = new string(title.Where(ch => !"[]:*?/\\".Contains(ch)).ToArray());
        return cleaned.Length is > 0 and <= 31 ? cleaned : (cleaned.Length == 0 ? "Sheet1" : cleaned[..31]);
    }
}
