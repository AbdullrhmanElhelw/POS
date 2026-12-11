using POS.Application.Modules.Cash.Shifts.Commands.RecordCashMovement;
using POS.Domain.Cash;

namespace POS.Web.Models;

public sealed class CashMovementFormModel
{
    public CashMovementType Type { get; set; } = CashMovementType.Deposit;
    public decimal Amount { get; set; }
    public string? Note { get; set; }

    public RecordCashMovementCommand ToCommand(int shiftId) => new() { ShiftId = shiftId, Type = Type, Amount = Amount, Note = Note };
}
