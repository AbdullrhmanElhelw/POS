using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Users.Commands.ResetUserPassword;

public sealed record ResetUserPasswordCommand(Guid UserId, string NewPassword) : ICommand, IRequirePermission
{
    public string Permission => Permissions.UsersManage;
}
