using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.Registers.Commands.SetRegisterActive;

public sealed record SetRegisterActiveCommand(int RegisterId, bool IsActive) : ICommand, IRequirePermission
{
    public string Permission => Permissions.CashManage;
}
