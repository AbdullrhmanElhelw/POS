using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Inventory.Stock;
using POS.Application.Modules.Settings;
using POS.Domain.Cash;
using POS.Domain.Common;
using POS.Domain.Settings;

namespace POS.Application.Modules.Cash.Shifts.Commands.CloseShift;

public sealed class CloseShiftCommandHandler(
    ICashRepository repository,
    IBusinessSettingsRepository settingsRepository,
    BusinessSettingsProvider settingsProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CloseShiftCommand, Result>
{
    public async Task<Result> Handle(CloseShiftCommand request, CancellationToken cancellationToken)
    {
        var advancedDate = false;
        var result = await ConcurrencyRetry.RunAsync(unitOfWork, async () =>
        {
            var shift = await repository.GetShiftAsync(request.ShiftId, cancellationToken)
                ?? throw new DomainException(CashErrors.ShiftNotFound);
            shift.Close(request.CountedAmount);

            var settings = await settingsRepository.GetForUpdateAsync(cancellationToken);
            if (settings.WorkMode == WorkMode.DailyClose)
            {
                var closedDate = shift.BusinessDate ?? settings.GetEffectiveBusinessDate(DateOnly.FromDateTime(DateTime.Now));
                settings.SetBusinessDate(closedDate.AddDays(1));
                advancedDate = true;
            }
        }, cancellationToken);

        if (result.IsSuccess && advancedDate)
        {
            settingsProvider.Invalidate();
        }

        return result;
    }
}
