using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.Shifts.Queries.GetShift;

public sealed class GetShiftQueryHandler(ICashRepository repository) : IRequestHandler<GetShiftQuery, Result<CashShiftDto>>
{
    public async Task<Result<CashShiftDto>> Handle(GetShiftQuery request, CancellationToken cancellationToken)
    {
        var shift = await repository.GetShiftDtoAsync(request.ShiftId, cancellationToken);
        return shift is null
            ? Result<CashShiftDto>.Failure(CashErrors.ShiftNotFound)
            : Result<CashShiftDto>.Success(shift);
    }
}
