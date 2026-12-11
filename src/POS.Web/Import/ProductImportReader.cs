using System.Text;
using ClosedXML.Excel;
using POS.Application.Modules.Catalog.Products.Import;

namespace POS.Web.Import;

/// <summary>Reads a CSV or XLSX file into import rows. Columns are found by header name, in any order.</summary>
public static class ProductImportReader
{
    public static readonly string[] Columns =
        ["Name", "SKU", "Barcode", "Category", "Brand", "Unit", "PurchaseCost", "SellingPrice", "MinimumStock", "Description"];

    public static IReadOnlyList<ProductImportRow> Read(Stream stream, string fileName)
    {
        var table = Path.GetExtension(fileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase)
            ? ReadXlsx(stream)
            : ReadCsv(stream);
        return ToRows(table);
    }

    public static string Template() =>
        string.Join(',', Columns) + "\r\n" +
        "Sample product,SKU-001,6221234567890,Drinks,Brand A,Piece,10,15,5,Optional description\r\n";

    private static List<ProductImportRow> ToRows(List<string[]> table)
    {
        if (table.Count == 0)
        {
            return [];
        }

        var header = table[0].Select(h => h.Trim().Replace(" ", string.Empty)).ToList();
        int Index(string name) => header.FindIndex(h => h.Equals(name, StringComparison.OrdinalIgnoreCase));
        var map = Columns.ToDictionary(c => c, Index);
        string? Cell(string[] cells, string column) => map[column] is var i and >= 0 && i < cells.Length ? cells[i].Trim() : null;

        var rows = new List<ProductImportRow>();
        for (var i = 1; i < table.Count; i++)
        {
            var cells = table[i];
            if (cells.All(string.IsNullOrWhiteSpace))
            {
                continue;
            }

            rows.Add(new ProductImportRow(
                i + 1,
                Cell(cells, "Name") ?? string.Empty,
                Cell(cells, "SKU") ?? string.Empty,
                Cell(cells, "Barcode"),
                Cell(cells, "Category") ?? string.Empty,
                Cell(cells, "Brand"),
                Cell(cells, "Unit") ?? string.Empty,
                Cell(cells, "PurchaseCost"),
                Cell(cells, "SellingPrice"),
                Cell(cells, "MinimumStock"),
                Cell(cells, "Description")));
        }

        return rows;
    }

    private static List<string[]> ReadXlsx(Stream stream)
    {
        using var workbook = new XLWorkbook(stream);
        var sheet = workbook.Worksheets.First();
        var used = sheet.RangeUsed();
        if (used is null)
        {
            return [];
        }

        var table = new List<string[]>();
        var columns = used.ColumnCount();
        foreach (var row in used.Rows())
        {
            table.Add(Enumerable.Range(1, columns).Select(c => row.Cell(c).GetFormattedString()).ToArray());
        }

        return table;
    }

    private static List<string[]> ReadCsv(Stream stream)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var text = reader.ReadToEnd();
        var firstLine = text.Split('\n', 2)[0];
        var delimiter = firstLine.Count(c => c == ';') > firstLine.Count(c => c == ',') ? ';' : ',';

        var table = new List<string[]>();
        var cells = new List<string>();
        var cell = new StringBuilder();
        var quoted = false;
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (quoted)
            {
                if (c == '"' && i + 1 < text.Length && text[i + 1] == '"')
                {
                    cell.Append('"');
                    i++;
                }
                else if (c == '"')
                {
                    quoted = false;
                }
                else
                {
                    cell.Append(c);
                }
            }
            else if (c == '"')
            {
                quoted = true;
            }
            else if (c == delimiter)
            {
                cells.Add(cell.ToString());
                cell.Clear();
            }
            else if (c is '\r' or '\n')
            {
                if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                {
                    i++;
                }

                cells.Add(cell.ToString());
                cell.Clear();
                table.Add([.. cells]);
                cells.Clear();
            }
            else
            {
                cell.Append(c);
            }
        }

        if (cell.Length > 0 || cells.Count > 0)
        {
            cells.Add(cell.ToString());
            table.Add([.. cells]);
        }

        return table;
    }
}
