using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Identity.Users.Commands.ResetUserPassword;

public sealed class ResetUserPasswordCommandHandler(IIdentityGateway gateway)
    : IRequestHandler<ResetUserPasswordCommand, Result>
{
    public Task<Result> Handle(ResetUserPasswordCommand request, CancellationToken cancellationToken) =>
        gateway.ResetPasswordAsync(request.UserId, request.NewPassword, cancellationToken);
}
