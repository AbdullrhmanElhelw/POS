using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Restaurant;
using POS.Application.Modules.Settings;
using POS.Domain.Sales;

namespace POS.Application.Modules.Printing.Commands;

public sealed class PrintKitchenTicketCommandHandler(
    IExtendedPosService extendedPos,
    BusinessSettingsProvider settings,
    IReceiptImageRenderer renderer,
    IPrinterTransport transport) : IRequestHandler<PrintKitchenTicketCommand, Result>
{
    public async Task<Result> Handle(PrintKitchenTicketCommand request, CancellationToken cancellationToken)
    {
        var business = await settings.GetAsync(cancellationToken);
        var kitchenConfig = PrintJobBuilder.KitchenConfigFrom(business) ?? PrintJobBuilder.ConfigFrom(business);
        if (kitchenConfig is null)
        {
            return Result.Failure(PrinterException.NotConfigured);
        }

        var order = await extendedPos.GetTableOrderByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure(SalesErrors.NotFound);
        }

        try
        {
            var document = ReceiptDocumentFactory.KitchenFromTableOrder(order, request.Arabic);
            await transport.SendAsync(kitchenConfig, PrintJobBuilder.Build(document, kitchenConfig, renderer), cancellationToken);
            return Result.Success();
        }
        catch (PrinterException ex)
        {
            return Result.Failure(ex.Code);
        }
    }
}
