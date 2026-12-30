using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Settings;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.BusinessDay;

public sealed class StartBusinessDayCommandHandler(
    ICashRepository repository,
    IBusinessSettingsRepository settingsRepository,
    BusinessSettingsProvider settingsProvider,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<StartBusinessDayCommand, Result<int>>
{
    public async Task<Result<int>> Handle(StartBusinessDayCommand request, CancellationToken cancellationToken)
    {
        if (await repository.GetAnyOpenShiftIdAsync(cancellationToken) is { } existingShiftId)
        {
            return Result<int>.Success(existingShiftId);
        }

        CashRegister? register = null;
        if (request.RegisterId is int requestedId && requestedId > 0)
        {
            register = await repository.GetRegisterAsync(requestedId, cancellationToken);
        }
        else
        {
            var activeRegisters = await repository.ListRegistersAsync(activeOnly: true, cancellationToken);
            if (activeRegisters.Count > 0)
            {
                register = await repository.GetRegisterAsync(activeRegisters[0].Id, cancellationToken);
            }
        }

        if (register is null)
        {
            return Result<int>.Failure(CashErrors.RegisterNotFound);
        }

        if (!register.IsActive)
        {
            return Result<int>.Failure(CashErrors.RegisterInactive);
        }

        var settings = await settingsRepository.GetForUpdateAsync(cancellationToken);
        var businessDate = settings.GetEffectiveBusinessDate(DateOnly.FromDateTime(DateTime.Now));
        settings.SetBusinessDate(businessDate);

        var shift = CashShift.Open(register.Id, currentUser.UserId, currentUser.UserName, request.OpeningAmount, businessDate);
        repository.AddShift(shift);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        settingsProvider.Invalidate();
        return Result<int>.Success(shift.Id);
    }
}
