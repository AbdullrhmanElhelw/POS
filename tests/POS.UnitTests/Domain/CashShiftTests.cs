using POS.Domain.Cash;
using POS.Domain.Common;

namespace POS.UnitTests.Domain;

public class CashShiftTests
{
    private static CashShift OpenShift(decimal opening = 100) => CashShift.Open(1, Guid.NewGuid(), "كاشير", opening);

    [Fact]
    public void Opening_needs_a_user_and_a_non_negative_amount()
    {
        Assert.Equal(CashErrors.UserRequired, Assert.Throws<DomainException>(() => CashShift.Open(1, null, "x", 0)).ErrorCode);
        Assert.Equal(CashErrors.OpeningInvalid, Assert.Throws<DomainException>(() => CashShift.Open(1, Guid.NewGuid(), "x", -1)).ErrorCode);
    }

    [Fact]
    public void Expected_amount_is_opening_plus_signed_movements()
    {
        var shift = OpenShift(100);

        shift.Record(CashMovementType.Sale, 50, "INV-1", null, null);
        shift.Record(CashMovementType.Deposit, 20, null, null, null);
        shift.Record(CashMovementType.Withdrawal, 30, null, "سحب", null);
        shift.Record(CashMovementType.Refund, 10, null, null, null);

        Assert.Equal(130, shift.ExpectedAmount);
    }

    [Fact]
    public void Cash_cannot_be_taken_out_beyond_what_is_in_the_drawer()
    {
        var shift = OpenShift(100);

        Assert.Equal(CashErrors.MovementInsufficient,
            Assert.Throws<DomainException>(() => shift.Record(CashMovementType.Withdrawal, 100.01m, null, null, null)).ErrorCode);
        Assert.Equal(CashErrors.MovementAmountInvalid,
            Assert.Throws<DomainException>(() => shift.Record(CashMovementType.Deposit, 0, null, null, null)).ErrorCode);
    }

    [Fact]
    public void Closing_records_the_difference_and_locks_the_shift()
    {
        var shift = OpenShift(100);
        shift.Record(CashMovementType.Sale, 40, null, null, null);

        shift.Close(135);

        Assert.Equal(CashShiftStatus.Closed, shift.Status);
        Assert.Equal(-5, shift.Difference);
        Assert.Equal(CashErrors.ShiftNotOpen, Assert.Throws<DomainException>(() => shift.Record(CashMovementType.Sale, 1, null, null, null)).ErrorCode);
        Assert.Equal(CashErrors.ShiftNotOpen, Assert.Throws<DomainException>(() => shift.Close(1)).ErrorCode);
    }

    [Fact]
    public void A_shift_is_reviewed_once_and_only_after_closing()
    {
        var shift = OpenShift();
        Assert.Equal(CashErrors.ShiftNotClosed, Assert.Throws<DomainException>(() => shift.Review(Guid.NewGuid())).ErrorCode);

        shift.Close(100);
        shift.Review(Guid.NewGuid());

        Assert.NotNull(shift.ReviewedAtUtc);
        Assert.Equal(CashErrors.AlreadyReviewed, Assert.Throws<DomainException>(() => shift.Review(Guid.NewGuid())).ErrorCode);
    }
}
