using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Sales;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.Shifts.Queries.GetMyOpenShift;

public sealed class GetMyOpenShiftQueryHandler(ICashRepository repository, ISalesSettings settings, ICurrentUser currentUser)
    : IRequestHandler<GetMyOpenShiftQuery, Result<CashShiftDto>>
{
    public async Task<Result<CashShiftDto>> Handle(GetMyOpenShiftQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
        {
            return Result<CashShiftDto>.Failure(CashErrors.NoOpenShift);
        }

        var business = await settings.GetAsync(cancellationToken);
        if (await repository.ResolveActiveShiftIdAsync(userId, business.WorkMode, cancellationToken) is not { } shiftId)
        {
            return Result<CashShiftDto>.Failure(CashErrors.NoOpenShift);
        }

        var shift = await repository.GetShiftDtoAsync(shiftId, cancellationToken);
        return shift is null
            ? Result<CashShiftDto>.Failure(CashErrors.NoOpenShift)
            : Result<CashShiftDto>.Success(shift);
    }
}
