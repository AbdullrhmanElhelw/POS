using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Settings.Commands.UpdateBackupSchedule;

public sealed class UpdateBackupScheduleCommandHandler(IBusinessSettingsRepository repository, BusinessSettingsProvider provider, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateBackupScheduleCommand, Result>
{
    public async Task<Result> Handle(UpdateBackupScheduleCommand request, CancellationToken cancellationToken)
    {
        var settings = await repository.GetForUpdateAsync(cancellationToken);
        settings.SetBackupSchedule(request.Enabled, request.Hour);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        provider.Invalidate();
        return Result.Success();
    }
}
