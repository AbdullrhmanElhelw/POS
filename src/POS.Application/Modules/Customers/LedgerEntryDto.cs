using POS.Domain.Customers;

namespace POS.Application.Modules.Customers;

public sealed record LedgerEntryDto(int Id, LedgerEntryType Type, decimal Amount, string? Reference, string? Note, DateTime CreatedAtUtc);
