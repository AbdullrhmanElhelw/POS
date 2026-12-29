namespace POS.Application.Modules.Sales;

/// <summary>Represents a single partial-void entry recorded against a sale.</summary>
public sealed record SaleVoidItemDto(
    int Id,
    int ProductId,
    string ProductName,
    decimal Quantity,
    decimal Amount,
    string Reason,
    string? VoidedBy,
    DateTime VoidedAtUtc);
