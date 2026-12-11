namespace POS.Application.Modules.Printing;

public sealed record ReceiptItemLine(string Name, string Quantity, string UnitPrice, string Total);

public sealed record ReceiptTotalLine(string Label, string Value, bool Strong = false);

/// <summary>Everything a receipt shows, already formatted as text. Both the text and the picture printers read it.</summary>
public sealed record ReceiptDocument(
    string Title,
    IReadOnlyList<string> Header,
    IReadOnlyList<string> Info,
    IReadOnlyList<ReceiptItemLine> Items,
    IReadOnlyList<ReceiptTotalLine> Totals,
    IReadOnlyList<string> Footer,
    bool RightToLeft,
    IReadOnlyList<string> ItemHeaders);
