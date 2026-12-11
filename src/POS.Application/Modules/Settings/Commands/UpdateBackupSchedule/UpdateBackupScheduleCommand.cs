using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Settings.Commands.UpdateBackupSchedule;

/// <summary>Turns the automatic daily backup on or off and sets its local hour (0-23).</summary>
public sealed record UpdateBackupScheduleCommand(bool Enabled, int Hour) : ICommand, IRequirePermission
{
    public string Permission => Permissions.SettingsManage;
}
