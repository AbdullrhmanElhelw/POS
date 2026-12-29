namespace POS.Application.Modules.Customers;

/// <summary><paramref name="Balance"/> is what the customer owes: credit sales minus payments.</summary>
public sealed record CustomerDto(
    int Id,
    string Name,
    string? Phone,
    string? Email,
    string? Address,
    string? Group,
    string? Notes,
    decimal CreditLimit,
    bool IsActive,
    decimal Balance,
    int? DeliveryZoneId = null);
