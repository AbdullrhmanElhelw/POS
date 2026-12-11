using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Identity.Roles.Commands.DeleteRole;

public sealed class DeleteRoleCommandHandler(IIdentityGateway gateway) : IRequestHandler<DeleteRoleCommand, Result>
{
    public Task<Result> Handle(DeleteRoleCommand request, CancellationToken cancellationToken) =>
        gateway.DeleteRoleAsync(request.RoleName, cancellationToken);
}
