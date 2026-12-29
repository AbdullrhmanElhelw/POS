using System.Text;
using ClosedXML.Excel;
using POS.Application.Modules.Catalog.Lookups.Management;

namespace POS.Web.Import;

/// <summary>Reads a CSV or XLSX file into lookup bulk entries and builds Excel templates per lookup kind.</summary>
public static class LookupImportReader
{
    private static readonly string[] NameHeaders = ["Name", "الاسم", "اسم"];
    private static readonly string[] ParentHeaders = ["Parent", "ParentCategory", "التصنيف الرئيسي", "التصنيفرئيسي", "التصنيف_الرئيسي"];
    private static readonly string[] SymbolHeaders = ["Symbol", "الرمز", "رمز"];

    public static IReadOnlyList<BulkLookupEntry> Read(Stream stream, string fileName, LookupKind kind)
    {
        var table = Path.GetExtension(fileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase)
            ? ReadXlsx(stream)
            : ReadCsv(stream);
        return ToEntries(table, kind);
    }

    public static byte[] BuildExcelTemplate(LookupKind kind)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add(kind.ToString());

        switch (kind)
        {
            case LookupKind.Category:
                sheet.Cell(1, 1).Value = "Name";
                sheet.Cell(1, 2).Value = "Parent";
                sheet.Cell(2, 1).Value = "المشروبات";
                sheet.Cell(2, 2).Value = "";
                sheet.Cell(3, 1).Value = "مشروبات ساخنة";
                sheet.Cell(3, 2).Value = "المشروبات";
                break;
            case LookupKind.Unit:
                sheet.Cell(1, 1).Value = "Name";
                sheet.Cell(1, 2).Value = "Symbol";
                sheet.Cell(2, 1).Value = "قطعة";
                sheet.Cell(2, 2).Value = "pcs";
                sheet.Cell(3, 1).Value = "كيلوجرام";
                sheet.Cell(3, 2).Value = "kg";
                break;
            default:
                sheet.Cell(1, 1).Value = "Name";
                sheet.Cell(2, 1).Value = "المراعي";
                sheet.Cell(3, 1).Value = "جهينة";
                break;
        }

        sheet.Row(1).Style.Font.Bold = true;
        sheet.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        workbook.SaveAs(ms);
        return ms.ToArray();
    }

    private static List<BulkLookupEntry> ToEntries(List<string[]> table, LookupKind kind)
    {
        if (table.Count <= 1)
        {
            return [];
        }

        var header = table[0].Select(NormalizeHeader).ToList();
        int FindCol(string[] aliases) =>
            header.FindIndex(h => aliases.Any(a => NormalizeHeader(a).Equals(h, StringComparison.OrdinalIgnoreCase)));

        var nameIndex = FindCol(NameHeaders);
        var parentIndex = FindCol(ParentHeaders);
        var symbolIndex = FindCol(SymbolHeaders);

        // Fallback to positional columns if header wasn't recognized
        if (nameIndex < 0)
        {
            nameIndex = 0;
        }

        if (kind == LookupKind.Category && parentIndex < 0 && header.Count > 1)
        {
            parentIndex = 1;
        }

        if (kind == LookupKind.Unit && symbolIndex < 0 && header.Count > 1)
        {
            symbolIndex = 1;
        }

        var entries = new List<BulkLookupEntry>();
        for (var i = 1; i < table.Count; i++)
        {
            var cells = table[i];
            if (cells.All(string.IsNullOrWhiteSpace))
            {
                continue;
            }

            var name = nameIndex >= 0 && nameIndex < cells.Length ? cells[nameIndex].Trim() : string.Empty;
            var parent = parentIndex >= 0 && parentIndex < cells.Length ? cells[parentIndex].Trim() : null;
            var symbol = symbolIndex >= 0 && symbolIndex < cells.Length ? cells[symbolIndex].Trim() : null;

            entries.Add(new BulkLookupEntry(
                RowNumber: i + 1,
                Name: name,
                Symbol: string.IsNullOrWhiteSpace(symbol) ? null : symbol,
                ParentId: null,
                ParentName: string.IsNullOrWhiteSpace(parent) ? null : parent));
        }

        return entries;
    }

    private static string NormalizeHeader(string value) =>
        value.Trim().Replace(" ", string.Empty).Replace("_", string.Empty);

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
                table.Add(cells.ToArray());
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
            table.Add(cells.ToArray());
        }

        return table;
    }
}
