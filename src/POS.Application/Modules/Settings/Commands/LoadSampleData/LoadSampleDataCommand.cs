using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Settings.Commands.LoadSampleData;

/// <summary>Adds demo categories, products, a customer, a supplier and a register to an empty installation.</summary>
public sealed record LoadSampleDataCommand : ICommand, IRequirePermission
{
    public string Permission => Permissions.SettingsManage;
}
