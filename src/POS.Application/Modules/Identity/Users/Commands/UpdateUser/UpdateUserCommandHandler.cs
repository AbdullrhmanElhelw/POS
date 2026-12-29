using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandHandler(IIdentityGateway gateway, ICurrentUser currentUser)
    : IRequestHandler<UpdateUserCommand, Result>
{
    public Task<Result> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        UserDeactivationPolicy.EnsureAllowed(currentUser.UserId, request.Id, request.IsActive);
        return UpdateAsync(request, cancellationToken);
    }

    private async Task<Result> UpdateAsync(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await gateway.GetUserAsync(request.Id, cancellationToken);
        if (existingUser is null)
        {
            return Result.Failure(IdentityErrors.UserNotFound);
        }

        AdminRoleChangePolicy.EnsureAllowed(currentUser.UserId, request.Id, existingUser.RoleName, request.RoleName);

        return await gateway.UpdateUserAsync(
            request.Id,
            new UserProfile(request.UserName.Trim(), request.FullName.Trim(), request.RoleName, request.BranchId),
            request.IsActive,
            cancellationToken);
    }
}
