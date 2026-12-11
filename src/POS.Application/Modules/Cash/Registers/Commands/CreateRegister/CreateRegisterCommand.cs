using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.Registers.Commands.CreateRegister;

public sealed record CreateRegisterCommand : ICommand<int>, IRegisterFields, IRequirePermission
{
    public string Name { get; init; } = string.Empty;

    int? IRegisterFields.ExcludedRegisterId => null;

    string IRequirePermission.Permission => Permissions.CashManage;
}
