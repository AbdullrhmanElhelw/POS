namespace POS.Infrastructure.Purchasing;

/// <summary>Query shape that can be filtered in SQL before it is mapped to a DTO.</summary>
internal sealed class SupplierRow
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string? Email { get; init; }
    public string? Address { get; init; }
    public string? TaxNumber { get; init; }
    public bool IsActive { get; init; }
    public decimal Payable { get; init; }
}
