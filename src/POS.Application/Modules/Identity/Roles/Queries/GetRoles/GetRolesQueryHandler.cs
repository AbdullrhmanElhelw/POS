using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Identity.Roles.Queries.GetRoles;

public sealed class GetRolesQueryHandler(IIdentityGateway gateway)
    : IRequestHandler<GetRolesQuery, Result<IReadOnlyList<RoleDto>>>
{
    public async Task<Result<IReadOnlyList<RoleDto>>> Handle(GetRolesQuery request, CancellationToken cancellationToken) =>
        Result<IReadOnlyList<RoleDto>>.Success(await gateway.GetRolesAsync(cancellationToken));
}
