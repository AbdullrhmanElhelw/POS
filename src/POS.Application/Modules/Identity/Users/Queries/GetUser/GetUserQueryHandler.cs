using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Users.Queries.GetUser;

public sealed class GetUserQueryHandler(IIdentityGateway gateway) : IRequestHandler<GetUserQuery, Result<UserDto>>
{
    public async Task<Result<UserDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var user = await gateway.GetUserAsync(request.UserId, cancellationToken);
        return user is null
            ? Result<UserDto>.Failure(IdentityErrors.UserNotFound)
            : Result<UserDto>.Success(user);
    }
}
