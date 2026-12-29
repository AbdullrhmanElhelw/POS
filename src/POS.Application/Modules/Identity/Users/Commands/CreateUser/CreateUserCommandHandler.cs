using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Identity.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler(IIdentityGateway gateway)
    : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    public Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken) =>
        gateway.CreateUserAsync(
            new UserProfile(request.UserName.Trim(), request.FullName.Trim(), request.RoleName, request.BranchId),
            request.Password,
            cancellationToken);
}
