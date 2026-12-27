using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Settings.Commands.UpdatePrinter;

public sealed class UpdatePrinterCommandHandler(IBusinessSettingsRepository repository, BusinessSettingsProvider provider, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePrinterCommand, Result>
{
    public async Task<Result> Handle(UpdatePrinterCommand request, CancellationToken cancellationToken)
    {
        var settings = await repository.GetForUpdateAsync(cancellationToken);
        settings.SetPrinter(request.Mode, request.Target, request.PaperMm, request.PrintAfterSale, request.KickDrawer, request.Raster);
        settings.SetKitchenPrinter(request.KitchenMode, request.KitchenTarget);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        provider.Invalidate();
        return Result.Success();
    }
}
