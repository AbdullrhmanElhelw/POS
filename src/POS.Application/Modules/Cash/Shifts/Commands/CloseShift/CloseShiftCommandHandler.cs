using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Inventory.Stock;
using POS.Domain.Cash;
using POS.Domain.Common;

namespace POS.Application.Modules.Cash.Shifts.Commands.CloseShift;

public sealed class CloseShiftCommandHandler(ICashRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<CloseShiftCommand, Result>
{
    public Task<Result> Handle(CloseShiftCommand request, CancellationToken cancellationToken) =>
        ConcurrencyRetry.RunAsync(unitOfWork, async () =>
        {
            var shift = await repository.GetShiftAsync(request.ShiftId, cancellationToken)
                ?? throw new DomainException(CashErrors.ShiftNotFound);
            shift.Close(request.CountedAmount);
        }, cancellationToken);
}
