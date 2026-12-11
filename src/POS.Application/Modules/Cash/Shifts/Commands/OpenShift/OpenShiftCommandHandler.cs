using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.Shifts.Commands.OpenShift;

/// <summary>One open shift per register and one per cashier: a cashier cannot run two drawers at once.</summary>
public sealed class OpenShiftCommandHandler(ICashRepository repository, IUnitOfWork unitOfWork, ICurrentUser currentUser)
    : IRequestHandler<OpenShiftCommand, Result<int>>
{
    public async Task<Result<int>> Handle(OpenShiftCommand request, CancellationToken cancellationToken)
    {
        var register = await repository.GetRegisterAsync(request.RegisterId, cancellationToken);
        if (register is null)
        {
            return Result<int>.Failure(CashErrors.RegisterNotFound);
        }

        if (!register.IsActive)
        {
            return Result<int>.Failure(CashErrors.RegisterInactive);
        }

        if (await repository.HasOpenShiftOnRegisterAsync(register.Id, cancellationToken))
        {
            return Result<int>.Failure(CashErrors.RegisterBusy);
        }

        if (currentUser.UserId is { } userId && await repository.GetOpenShiftIdForUserAsync(userId, cancellationToken) is not null)
        {
            return Result<int>.Failure(CashErrors.UserHasOpenShift);
        }

        var shift = CashShift.Open(register.Id, currentUser.UserId, currentUser.UserName, request.OpeningAmount);
        repository.AddShift(shift);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(shift.Id);
    }
}
