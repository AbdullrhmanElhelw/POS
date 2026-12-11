using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Settings.Commands.SetBusinessLogo;

/// <summary>Sets the business logo shown in the menu and on invoices. A null <see cref="Content"/> removes it.</summary>
public sealed record SetBusinessLogoCommand(byte[]? Content, string? ContentType) : ICommand, IRequirePermission
{
    public string Permission => Permissions.SettingsManage;
}
