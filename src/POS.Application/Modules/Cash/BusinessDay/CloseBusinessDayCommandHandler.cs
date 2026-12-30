using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Inventory.Stock;
using POS.Application.Modules.Settings;
using POS.Domain.Cash;
using POS.Domain.Common;

namespace POS.Application.Modules.Cash.BusinessDay;

public sealed class CloseBusinessDayCommandHandler(
    ICashRepository repository,
    IBusinessSettingsRepository settingsRepository,
    BusinessSettingsProvider settingsProvider,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseBusinessDayCommand, Result<ClosedBusinessDayDto>>
{
    public async Task<Result<ClosedBusinessDayDto>> Handle(CloseBusinessDayCommand request, CancellationToken cancellationToken)
    {
        ClosedBusinessDayDto? closed = null;
        var result = await ConcurrencyRetry.RunAsync(unitOfWork, async () =>
        {
            var shift = await repository.GetShiftAsync(request.ShiftId, cancellationToken)
                ?? throw new DomainException(CashErrors.ShiftNotFound);
            shift.Close(request.CountedAmount);

            var settings = await settingsRepository.GetForUpdateAsync(cancellationToken);
            var closedDate = shift.BusinessDate ?? settings.GetEffectiveBusinessDate(DateOnly.FromDateTime(DateTime.Now));
            var nextDate = closedDate.AddDays(1);
            settings.SetBusinessDate(nextDate);
            closed = new ClosedBusinessDayDto(shift.Id, closedDate, nextDate);
        }, cancellationToken);

        if (!result.IsSuccess || closed is null)
        {
            return Result<ClosedBusinessDayDto>.FromErrors(result.Errors);
        }

        settingsProvider.Invalidate();
        return Result<ClosedBusinessDayDto>.Success(closed);
    }
}
