using POS.Application.Common.Messaging;
using POS.Domain.Cash;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.Shifts.Commands.RecordCashMovement;

/// <summary>A manual deposit or withdrawal. Sales, expenses and refunds are posted by their own workflows.</summary>
public sealed record RecordCashMovementCommand : ICommand, IRequirePermission
{
    public int ShiftId { get; init; }
    public CashMovementType Type { get; init; }
    public decimal Amount { get; init; }
    public string? Reference { get; init; }
    public string? Note { get; init; }

    string IRequirePermission.Permission => Permissions.CashMove;
}
