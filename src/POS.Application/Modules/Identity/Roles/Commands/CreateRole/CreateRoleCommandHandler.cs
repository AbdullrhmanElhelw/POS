using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Roles.Commands.CreateRole;

public sealed class CreateRoleCommandHandler(IIdentityGateway gateway) : IRequestHandler<CreateRoleCommand, Result>
{
    public Task<Result> Handle(CreateRoleCommand request, CancellationToken cancellationToken) =>
        gateway.CreateRoleAsync(RolePermissionSet.Create(request.RoleName, request.Permissions), cancellationToken);
}
