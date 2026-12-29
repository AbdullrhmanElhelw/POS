namespace POS.Application.Modules.Restaurant;

/// <summary>Represents a single partial-void item entry in the voids &amp; returns report.</summary>
public sealed record PartialVoidReportRowDto(
    int Id,
    int SaleId,
    int ReceiptSequence,
    string SaleNumber,
    string ProductName,
    decimal Quantity,
    decimal Amount,
    string Reason,
    string? VoidedBy,
    DateTime VoidedAtUtc);
