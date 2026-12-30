using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Backup;

public sealed record RestoreBackupCommand(string FileName) : ICommand, IRequirePermission
{
    public string Permission => Permissions.SystemBackup;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.SettingsManage];
}
