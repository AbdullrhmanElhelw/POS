using Microsoft.EntityFrameworkCore;
using POS.Application.Common.Paging;
using POS.Application.Modules.Audit;
using POS.Application.Modules.Audit.Queries.SearchAuditLog;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Audit;

public sealed class AuditRepository(PosDbContext db) : IAuditRepository
{
    public async Task<PagedResult<AuditLogDto>> SearchAsync(SearchAuditLogQuery query, CancellationToken cancellationToken)
    {
        var logs = db.AuditLogs.AsNoTracking();

        if (query.EntityType is not null)
        {
            logs = logs.Where(a => a.EntityType == query.EntityType);
        }

        if (query.Term is not null)
        {
            logs = logs.Where(a => a.UserName.Contains(query.Term) || a.EntityType.Contains(query.Term) || (a.Changes != null && a.Changes.Contains(query.Term)));
        }

        var totalCount = await logs.CountAsync(cancellationToken);
        var items = await logs
            .OrderByDescending(a => a.OccurredAtUtc).ThenByDescending(a => a.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(a => new AuditLogDto(a.Id, a.OccurredAtUtc, a.UserName, a.Action, a.EntityType, a.EntityId, a.Changes))
            .ToListAsync(cancellationToken);

        return new PagedResult<AuditLogDto>(items, totalCount, query.Page, query.PageSize);
    }
}
