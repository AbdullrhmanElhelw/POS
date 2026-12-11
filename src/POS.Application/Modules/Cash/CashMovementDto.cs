using POS.Domain.Cash;

namespace POS.Application.Modules.Cash;

public sealed record CashMovementDto(int Id, CashMovementType Type, decimal Amount, string? Reference, string? Note, DateTime CreatedAtUtc);
