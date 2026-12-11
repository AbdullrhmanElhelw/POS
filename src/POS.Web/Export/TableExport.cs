namespace POS.Web.Export;

/// <summary>A titled table that can be written as CSV, Excel or PDF.</summary>
public sealed record TableExport(string Title, IReadOnlyList<string> Headers, IReadOnlyList<IReadOnlyList<object?>> Rows)
{
    public static TableExport Create(string title, string[] headers, IEnumerable<object?[]> rows) =>
        new(title, headers, rows.Select(r => (IReadOnlyList<object?>)r).ToList());
}
