using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Roles.Commands.SetRolePermissions;

public sealed class SetRolePermissionsCommandHandler(IIdentityGateway gateway)
    : IRequestHandler<SetRolePermissionsCommand, Result>
{
    public Task<Result> Handle(SetRolePermissionsCommand request, CancellationToken cancellationToken) =>
        gateway.SetRolePermissionsAsync(RolePermissionSet.Create(request.RoleName, request.Permissions), cancellationToken);
}
