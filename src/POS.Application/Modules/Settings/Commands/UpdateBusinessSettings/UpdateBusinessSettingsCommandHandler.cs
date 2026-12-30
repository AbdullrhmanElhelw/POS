using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Settings;

namespace POS.Application.Modules.Settings.Commands.UpdateBusinessSettings;

public sealed class UpdateBusinessSettingsCommandHandler(IBusinessSettingsRepository repository, BusinessSettingsProvider provider, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateBusinessSettingsCommand, Result>
{
    public async Task<Result> Handle(UpdateBusinessSettingsCommand request, CancellationToken cancellationToken)
    {
        var settings = await repository.GetForUpdateAsync(cancellationToken);
        settings.Update(new BusinessSettingsValues(
            request.BusinessName, request.TaxRatePercent, request.ReceiptFooter, request.CurrencySymbol, request.InvoicePrefix,
            request.MaxDiscountPercent, request.AllowNegativeStock, request.Phone, request.Address, request.TaxNumber, request.ThermalReceipt,
            request.CurrencyCode, request.CurrencySymbolBefore, request.CurrencyDecimals, request.WorkMode, request.ActivePriceTier,
            request.TaxEnabled, request.ServiceChargeEnabled, request.ServiceChargePercent));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        provider.Invalidate();
        return Result.Success();
    }
}
