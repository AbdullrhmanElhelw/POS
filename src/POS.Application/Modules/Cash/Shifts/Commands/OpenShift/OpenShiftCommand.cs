using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.Shifts.Commands.OpenShift;

public sealed record OpenShiftCommand(int RegisterId, decimal OpeningAmount) : ICommand<int>, IRequirePermission
{
    public string Permission => Permissions.CashShiftOpen;
}
