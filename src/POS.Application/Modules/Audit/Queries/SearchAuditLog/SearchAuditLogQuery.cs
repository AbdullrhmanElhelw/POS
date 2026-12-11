using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Audit.Queries.SearchAuditLog;

public sealed record SearchAuditLogQuery : IQuery<PagedResult<AuditLogDto>>, IRequirePermission
{
    public const int MaxPageSize = 100;

    public string? Term { get; init; }
    public string? EntityType { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 25;

    string IRequirePermission.Permission => Permissions.AuditView;
}
