using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Settings.Commands.UpdateExpenseApproval;

/// <summary>When on, expenses recorded by users without the approve permission wait for approval. Off by default.</summary>
public sealed record UpdateExpenseApprovalCommand(bool Required) : ICommand, IRequirePermission
{
    public string Permission => Permissions.SettingsManage;
}
