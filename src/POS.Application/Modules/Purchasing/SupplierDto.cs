namespace POS.Application.Modules.Purchasing;

/// <summary><paramref name="Payable"/> is what we owe: received goods minus payments and returned goods.</summary>
public sealed record SupplierDto(
    int Id,
    string Name,
    string? Phone,
    string? Email,
    string? Address,
    string? TaxNumber,
    bool IsActive,
    decimal Payable);
