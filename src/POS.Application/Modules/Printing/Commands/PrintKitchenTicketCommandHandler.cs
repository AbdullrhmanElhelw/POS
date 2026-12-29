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
    IPrinterTransport transport,
    IServiceProvider services) : IRequestHandler<PrintKitchenTicketCommand, Result>
{
    public async Task<Result> Handle(PrintKitchenTicketCommand request, CancellationToken cancellationToken)
    {
        var business = await settings.GetAsync(cancellationToken);
        var fallbackConfig = PrintJobBuilder.KitchenConfigFrom(business) ?? PrintJobBuilder.ConfigFrom(business);

        var order = await extendedPos.GetTableOrderByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure(SalesErrors.NotFound);
        }

        var deltaItems = order.Items.Where(i => i.LastDeltaQuantity > 0).ToList();
        var printable = deltaItems.Count > 0 ? deltaItems : order.Items;
        var routing = services.GetService(typeof(IKitchenPrinterRoutingService)) as IKitchenPrinterRoutingService;
        var routed = routing is not null
            ? await routing.ResolveProductTargetsAsync(printable.Select(i => i.ProductId), business.KitchenRoutingLevel, fallbackConfig, cancellationToken)
            : printable.Select(i => i.ProductId).Distinct().ToDictionary(id => id, _ => fallbackConfig is not null ? new ResolvedKitchenTarget(fallbackConfig, string.Empty) : null);
        if (!routed.Values.Any(v => v is not null))
        {
            return Result.Failure(PrinterException.NotConfigured);
        }

        try
        {
            var groups = printable
                .Select(item => new { Item = item, Target = routed.GetValueOrDefault(item.ProductId) })
                .Where(x => x.Target is not null)
                .GroupBy(x => (x.Target!.Config.Mode, x.Target.Config.Target, x.Target.Config.PaperMm, x.Target.StationName));

            foreach (var group in groups)
            {
                var target = group.First().Target!;
                var document = ReceiptDocumentFactory.KitchenFromTableOrderItems(
                    order, group.Select(x => x.Item).ToList(), request.Arabic, stationName: target.StationName);
                await transport.SendAsync(target.Config, PrintJobBuilder.Build(document, target.Config, renderer), cancellationToken);
            }

            if (business.PrintBackupReceipt && PrintJobBuilder.ConfigFrom(business) is { } cashierConfig)
            {
                var backupDoc = ReceiptDocumentFactory.BackupFromTableOrder(order, request.Arabic);
                await transport.SendAsync(cashierConfig, PrintJobBuilder.Build(backupDoc, cashierConfig, renderer), cancellationToken);
            }

            return Result.Success();
        }
        catch (PrinterException ex)
        {
            return Result.Failure(ex.Code);
        }
    }
}
