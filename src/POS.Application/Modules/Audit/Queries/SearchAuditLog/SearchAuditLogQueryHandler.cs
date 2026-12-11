using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Audit.Queries.SearchAuditLog;

public sealed class SearchAuditLogQueryHandler(IAuditRepository repository)
    : IRequestHandler<SearchAuditLogQuery, Result<PagedResult<AuditLogDto>>>
{
    public async Task<Result<PagedResult<AuditLogDto>>> Handle(SearchAuditLogQuery request, CancellationToken cancellationToken)
    {
        var normalized = request with
        {
            Term = string.IsNullOrWhiteSpace(request.Term) ? null : request.Term.Trim(),
            EntityType = string.IsNullOrWhiteSpace(request.EntityType) ? null : request.EntityType.Trim(),
            Page = Math.Max(1, request.Page),
            PageSize = Math.Clamp(request.PageSize, 1, SearchAuditLogQuery.MaxPageSize),
        };

        return Result<PagedResult<AuditLogDto>>.Success(await repository.SearchAsync(normalized, cancellationToken));
    }
}
