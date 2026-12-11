using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.Shifts.Commands.CloseShift;

public sealed record CloseShiftCommand(int ShiftId, decimal CountedAmount) : ICommand, IRequirePermission
{
    public string Permission => Permissions.CashShiftClose;
}
