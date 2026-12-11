using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.Shifts.Commands.ReviewShift;

public sealed record ReviewShiftCommand(int ShiftId) : ICommand, IRequirePermission
{
    public string Permission => Permissions.CashReview;
}
