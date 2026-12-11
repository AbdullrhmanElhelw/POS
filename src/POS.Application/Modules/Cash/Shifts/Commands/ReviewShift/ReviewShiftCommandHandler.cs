using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.Shifts.Commands.ReviewShift;

public sealed class ReviewShiftCommandHandler(ICashRepository repository, IUnitOfWork unitOfWork, ICurrentUser currentUser)
    : IRequestHandler<ReviewShiftCommand, Result>
{
    public async Task<Result> Handle(ReviewShiftCommand request, CancellationToken cancellationToken)
    {
        var shift = await repository.GetShiftAsync(request.ShiftId, cancellationToken);
        if (shift is null)
        {
            return Result.Failure(CashErrors.ShiftNotFound);
        }

        shift.Review(currentUser.UserId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
