using POS.Application.Modules.Cash.Shifts.Commands.OpenShift;

namespace POS.Web.Models;

public sealed class OpenShiftFormModel
{
    public int RegisterId { get; set; }
    public decimal OpeningAmount { get; set; }

    public OpenShiftCommand ToCommand() => new(RegisterId, OpeningAmount);
}
