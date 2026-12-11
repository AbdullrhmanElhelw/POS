using POS.Application.Common.Paging;
using POS.Application.Modules.Audit.Queries.SearchAuditLog;

namespace POS.Application.Modules.Audit;

public interface IAuditRepository
{
    Task<PagedResult<AuditLogDto>> SearchAsync(SearchAuditLogQuery query, CancellationToken cancellationToken);
}
