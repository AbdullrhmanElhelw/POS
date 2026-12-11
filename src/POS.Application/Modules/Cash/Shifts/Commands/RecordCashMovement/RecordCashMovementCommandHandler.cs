using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Inventory.Stock;
using POS.Domain.Cash;
using POS.Domain.Common;

namespace POS.Application.Modules.Cash.Shifts.Commands.RecordCashMovement;

public sealed class RecordCashMovementCommandHandler(ICashRepository repository, IUnitOfWork unitOfWork, ICurrentUser currentUser)
    : IRequestHandler<RecordCashMovementCommand, Result>
{
    public Task<Result> Handle(RecordCashMovementCommand request, CancellationToken cancellationToken) =>
        ConcurrencyRetry.RunAsync(unitOfWork, async () =>
        {
            var shift = await repository.GetShiftAsync(request.ShiftId, cancellationToken)
                ?? throw new DomainException(CashErrors.ShiftNotFound);
            shift.Record(request.Type, request.Amount, request.Reference, request.Note, currentUser.UserId);
        }, cancellationToken);
}
