using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Users.Commands.ChangeMyPassword;

public sealed class ChangeMyPasswordCommandHandler(IIdentityGateway gateway, ICurrentUser currentUser)
    : IRequestHandler<ChangeMyPasswordCommand, Result>
{
    public Task<Result> Handle(ChangeMyPasswordCommand request, CancellationToken cancellationToken) =>
        currentUser.UserId is { } id
            ? gateway.ChangePasswordAsync(id, request.CurrentPassword, request.NewPassword, cancellationToken)
            : Task.FromResult(Result.Failure(IdentityErrors.UserNotFound));
}
