using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Printing.Commands;

/// <summary>Prints a small test receipt on the saved printer settings.</summary>
public sealed record TestPrintCommand(bool Arabic = true) : ICommand, IRequirePermission
{
    public string Permission => Permissions.SettingsManage;
}
