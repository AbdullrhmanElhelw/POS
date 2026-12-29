using POS.Application.Common.Messaging;
using POS.Domain.Identity;
using POS.Domain.Settings;

namespace POS.Application.Modules.Branches.Commands.UpdateHqSyncConfig;

public sealed record UpdateHqSyncConfigCommand(
    SystemNodeRole NodeRole,
    string? HqUrl,
    string? BranchCode,
    string? BranchSyncKey) : ICommand, IRequirePermission
{
    string IRequirePermission.Permission => Permissions.SettingsManage;
}
