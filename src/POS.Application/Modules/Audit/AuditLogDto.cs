using POS.Domain.Audit;

namespace POS.Application.Modules.Audit;

public sealed record AuditLogDto(long Id, DateTime OccurredAtUtc, string UserName, AuditAction Action, string EntityType, int? EntityId, string? Changes);
