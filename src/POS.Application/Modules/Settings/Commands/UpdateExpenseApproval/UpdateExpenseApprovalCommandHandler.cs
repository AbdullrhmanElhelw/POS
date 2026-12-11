using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Settings.Commands.UpdateExpenseApproval;

public sealed class UpdateExpenseApprovalCommandHandler(IBusinessSettingsRepository repository, BusinessSettingsProvider provider, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateExpenseApprovalCommand, Result>
{
    public async Task<Result> Handle(UpdateExpenseApprovalCommand request, CancellationToken cancellationToken)
    {
        var settings = await repository.GetForUpdateAsync(cancellationToken);
        settings.SetExpenseApproval(request.Required);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        provider.Invalidate();
        return Result.Success();
    }
}
