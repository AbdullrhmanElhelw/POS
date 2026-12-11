using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Backup;

public sealed record GetBackupStatusQuery : IQuery<BackupStatusDto>, IRequirePermission
{
    public string Permission => Permissions.SettingsManage;
}
