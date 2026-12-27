using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Sales;
using POS.Application.Modules.Settings;
using POS.Domain.Sales;

namespace POS.Application.Modules.Printing.Commands;

public sealed class PrintSaleReceiptCommandHandler(
    ISalesRepository sales,
    BusinessSettingsProvider settings,
    IReceiptImageRenderer renderer,
    IPrinterTransport transport) : IRequestHandler<PrintSaleReceiptCommand, Result>
{
    public async Task<Result> Handle(PrintSaleReceiptCommand request, CancellationToken cancellationToken)
    {
        var business = await settings.GetAsync(cancellationToken);
        var config = PrintJobBuilder.ConfigFrom(business);
        var kitchenConfig = PrintJobBuilder.KitchenConfigFrom(business);
        if (config is null && kitchenConfig is null)
        {
            return Result.Failure(PrinterException.NotConfigured);
        }

        var sale = await sales.GetSaleDtoAsync(request.SaleId, cancellationToken);
        if (sale is null)
        {
            return Result.Failure(SalesErrors.NotFound);
        }

        try
        {
            if (config is not null)
            {
                var document = ReceiptDocumentFactory.FromSale(sale, business, request.Arabic);
                var job = PrintJobBuilder.Build(document, config, renderer);
                await transport.SendAsync(config, job, cancellationToken);
                if (sale.OrderType == OrderType.DineIn)
                {
                    await transport.SendAsync(config, job, cancellationToken);
                }
            }

            if (kitchenConfig is not null)
            {
                var kitchenDoc = ReceiptDocumentFactory.KitchenFromSale(sale, business, request.Arabic);
                await transport.SendAsync(kitchenConfig, PrintJobBuilder.Build(kitchenDoc, kitchenConfig, renderer), cancellationToken);
            }

            return Result.Success();
        }
        catch (PrinterException ex)
        {
            return Result.Failure(ex.Code);
        }
    }
}
