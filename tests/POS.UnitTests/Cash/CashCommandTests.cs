using POS.Application.Modules.Cash.Registers.Commands.CreateRegister;
using POS.Application.Modules.Cash.Registers.Commands.SetRegisterActive;
using POS.Application.Modules.Cash.Registers.Queries.ListRegisters;
using POS.Application.Modules.Cash.Shifts.Commands.CloseShift;
using POS.Application.Modules.Cash.Shifts.Commands.OpenShift;
using POS.Application.Modules.Cash.Shifts.Commands.RecordCashMovement;
using POS.Application.Modules.Cash.Shifts.Commands.ReviewShift;
using POS.Application.Modules.Cash.Shifts.Queries.GetMyOpenShift;
using POS.Application.Modules.Cash.Shifts.Queries.GetShift;
using POS.Domain.Cash;
using POS.Domain.Identity;
using POS.UnitTests.Support;

namespace POS.UnitTests.Cash;

public class CashCommandTests : IAsyncLifetime
{
    private TestApp _app = null!;
    private int _registerId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _app.User.UserId = Guid.NewGuid();
        _registerId = (await _app.Sender.Send(new CreateRegisterCommand { Name = "الصندوق 1" })).Value;
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public async Task Register_names_must_be_unique()
    {
        var duplicate = await _app.Sender.Send(new CreateRegisterCommand { Name = "الصندوق 1" });

        Assert.Contains(CashErrors.RegisterNameDuplicate, duplicate.Errors);
    }

    [Fact]
    public async Task A_register_and_a_cashier_can_have_only_one_open_shift()
    {
        var first = await _app.Sender.Send(new OpenShiftCommand(_registerId, 100));
        var sameRegister = await _app.Sender.Send(new OpenShiftCommand(_registerId, 50));
        var otherRegister = (await _app.Sender.Send(new CreateRegisterCommand { Name = "الصندوق 2" })).Value;
        var sameCashier = await _app.Sender.Send(new OpenShiftCommand(otherRegister, 50));

        Assert.True(first.IsSuccess);
        Assert.Contains(CashErrors.RegisterBusy, sameRegister.Errors);
        Assert.Contains(CashErrors.UserHasOpenShift, sameCashier.Errors);
    }

    [Fact]
    public async Task Full_shift_flow_calculates_expected_cash_and_difference()
    {
        var shiftId = (await _app.Sender.Send(new OpenShiftCommand(_registerId, 200))).Value;

        await _app.Sender.Send(new RecordCashMovementCommand { ShiftId = shiftId, Type = CashMovementType.Deposit, Amount = 50 });
        await _app.Sender.Send(new RecordCashMovementCommand { ShiftId = shiftId, Type = CashMovementType.Withdrawal, Amount = 80, Note = "مصروف نثرية" });
        var close = await _app.Sender.Send(new CloseShiftCommand(shiftId, 165));
        var shift = (await _app.Sender.Send(new GetShiftQuery(shiftId))).Value!;
        var review = await _app.Sender.Send(new ReviewShiftCommand(shiftId));

        Assert.True(close.IsSuccess);
        Assert.Equal(170, shift.ExpectedAmount);
        Assert.Equal(-5, shift.Difference);
        Assert.Equal(2, shift.Movements.Count);
        Assert.True(review.IsSuccess);
    }

    [Fact]
    public async Task A_closed_shift_refuses_new_movements_and_frees_the_register()
    {
        var shiftId = (await _app.Sender.Send(new OpenShiftCommand(_registerId, 10))).Value;
        await _app.Sender.Send(new CloseShiftCommand(shiftId, 10));

        var movement = await _app.Sender.Send(new RecordCashMovementCommand { ShiftId = shiftId, Type = CashMovementType.Deposit, Amount = 5 });
        var reopened = await _app.Sender.Send(new OpenShiftCommand(_registerId, 10));

        Assert.Contains(CashErrors.ShiftNotOpen, movement.Errors);
        Assert.True(reopened.IsSuccess);
    }

    [Fact]
    public async Task Only_manual_movement_types_are_accepted_from_the_command()
    {
        var shiftId = (await _app.Sender.Send(new OpenShiftCommand(_registerId, 10))).Value;

        var result = await _app.Sender.Send(new RecordCashMovementCommand { ShiftId = shiftId, Type = CashMovementType.Sale, Amount = 5 });

        Assert.Contains(CashErrors.MovementTypeInvalid, result.Errors);
    }

    [Fact]
    public async Task My_open_shift_is_found_only_while_open()
    {
        Assert.Contains(CashErrors.NoOpenShift, (await _app.Sender.Send(new GetMyOpenShiftQuery())).Errors);

        var shiftId = (await _app.Sender.Send(new OpenShiftCommand(_registerId, 10))).Value;
        Assert.Equal(shiftId, (await _app.Sender.Send(new GetMyOpenShiftQuery())).Value!.Id);

        await _app.Sender.Send(new CloseShiftCommand(shiftId, 10));
        Assert.False((await _app.Sender.Send(new GetMyOpenShiftQuery())).IsSuccess);
    }

    [Fact]
    public async Task A_register_with_an_open_shift_cannot_be_deactivated()
    {
        await _app.Sender.Send(new OpenShiftCommand(_registerId, 10));

        var result = await _app.Sender.Send(new SetRegisterActiveCommand(_registerId, false));
        var registers = (await _app.Sender.Send(new ListRegistersQuery())).Value!;

        Assert.Contains(CashErrors.RegisterBusy, result.Errors);
        Assert.NotNull(registers.Single().OpenShiftId);
    }

    [Fact]
    public async Task Users_without_the_permission_are_refused()
    {
        _app.User.Permissions = [Permissions.CashView];

        Assert.False((await _app.Sender.Send(new CreateRegisterCommand { Name = "x" })).IsSuccess);
        Assert.False((await _app.Sender.Send(new OpenShiftCommand(_registerId, 1))).IsSuccess);
    }
}
