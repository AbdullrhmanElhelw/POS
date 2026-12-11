using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Identity.Users.Queries.SearchUsers;

public sealed class SearchUsersQueryHandler(IIdentityGateway gateway)
    : IRequestHandler<SearchUsersQuery, Result<PagedResult<UserDto>>>
{
    public async Task<Result<PagedResult<UserDto>>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
    {
        var normalized = request with
        {
            Term = string.IsNullOrWhiteSpace(request.Term) ? null : request.Term.Trim(),
            Page = Math.Max(1, request.Page),
            PageSize = Math.Clamp(request.PageSize, 1, SearchUsersQuery.MaxPageSize),
        };

        return Result<PagedResult<UserDto>>.Success(await gateway.SearchUsersAsync(normalized, cancellationToken));
    }
}
