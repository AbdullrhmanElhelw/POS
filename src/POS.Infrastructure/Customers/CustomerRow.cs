namespace POS.Infrastructure.Customers;

/// <summary>Query shape that can be filtered in SQL before it is mapped to a DTO.</summary>
internal sealed class CustomerRow
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string? Email { get; init; }
    public string? Address { get; init; }
    public string? Group { get; init; }
    public string? Notes { get; init; }
    public decimal CreditLimit { get; init; }
    public int? DeliveryZoneId { get; init; }
    public bool IsActive { get; init; }
    public decimal Balance { get; init; }
}
