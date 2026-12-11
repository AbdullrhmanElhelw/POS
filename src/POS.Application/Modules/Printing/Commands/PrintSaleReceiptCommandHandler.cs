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
        if (config is null)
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
            var document = ReceiptDocumentFactory.FromSale(sale, business, request.Arabic);
            await transport.SendAsync(config, PrintJobBuilder.Build(document, config, renderer), cancellationToken);
            return Result.Success();
        }
        catch (PrinterException ex)
        {
            return Result.Failure(ex.Code);
        }
    }
}
