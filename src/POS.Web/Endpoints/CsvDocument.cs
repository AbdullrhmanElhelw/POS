using System.Globalization;
using System.Text;

namespace POS.Web.Endpoints;

/// <summary>Builds a CSV file that opens correctly in Excel, including Arabic text (UTF-8 with a byte-order mark).</summary>
public sealed class CsvDocument
{
    private readonly StringBuilder _builder = new();

    public CsvDocument Row(params object?[] cells)
    {
        _builder.AppendJoin(',', cells.Select(Format)).Append("\r\n");
        return this;
    }

    public byte[] ToBytes() => Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(_builder.ToString())).ToArray();

    private static string Format(object? cell) => cell switch
    {
        null => string.Empty,
        decimal d => d.ToString("0.####", CultureInfo.InvariantCulture),
        DateTime date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => Escape(cell.ToString() ?? string.Empty),
    };

    private static string Escape(string text) =>
        text.IndexOfAny([',', '"', '\r', '\n']) < 0 ? text : $"\"{text.Replace("\"", "\"\"")}\"";
}
