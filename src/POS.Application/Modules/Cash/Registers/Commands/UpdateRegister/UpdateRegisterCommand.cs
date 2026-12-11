using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.Registers.Commands.UpdateRegister;

public sealed record UpdateRegisterCommand : ICommand, IRegisterFields, IRequirePermission
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;

    int? IRegisterFields.ExcludedRegisterId => Id;

    string IRequirePermission.Permission => Permissions.CashManage;
}
