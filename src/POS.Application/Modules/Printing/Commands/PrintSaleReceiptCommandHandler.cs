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
    IPrinterTransport transport,
    IServiceProvider services) : IRequestHandler<PrintSaleReceiptCommand, Result>
{
    public async Task<Result> Handle(PrintSaleReceiptCommand request, CancellationToken cancellationToken)
    {
        var business = await settings.GetAsync(cancellationToken);
        var config = request.PrintReceipt
            ? (request.OverridePrinterMode is { } overrideMode
                ? (overrideMode == POS.Domain.Settings.PrinterMode.Browser || string.IsNullOrWhiteSpace(request.OverridePrinterTarget)
                    ? null
                    : new PrinterConfig(overrideMode, request.OverridePrinterTarget.Trim(), business.PrinterPaperMm, business.PrinterRaster, business.KickDrawer))
                : PrintJobBuilder.ConfigFrom(business))
            : null;
        var kitchenConfig = request.PrintKitchen ? PrintJobBuilder.KitchenConfigFrom(business) : null;

        var sale = await sales.GetSaleDtoAsync(request.SaleId, cancellationToken);
        if (sale is null)
        {
            return Result.Failure(SalesErrors.NotFound);
        }

        var routing = services.GetService(typeof(IKitchenPrinterRoutingService)) as IKitchenPrinterRoutingService;
        IReadOnlyDictionary<int, ResolvedKitchenTarget?>? routed = request.PrintKitchen
            ? (routing is not null
                ? await routing.ResolveProductTargetsAsync(sale.Items.Select(i => i.ProductId), business.KitchenRoutingLevel, kitchenConfig, cancellationToken)
                : sale.Items.Select(i => i.ProductId).Distinct().ToDictionary(id => id, _ => kitchenConfig is not null ? new ResolvedKitchenTarget(kitchenConfig, string.Empty) : null))
            : null;
        var hasAnyKitchen = routed?.Values.Any(v => v is not null) == true;

        if (config is null && !hasAnyKitchen)
        {
            return Result.Failure(PrinterException.NotConfigured);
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

            if (routed is not null && hasAnyKitchen)
            {
                var groups = sale.Items
                    .Select(item => new { Item = item, Target = routed.GetValueOrDefault(item.ProductId) })
                    .Where(x => x.Target is not null)
                    .GroupBy(x => (x.Target!.Config.Mode, x.Target.Config.Target, x.Target.Config.PaperMm, x.Target.StationName));

                foreach (var group in groups)
                {
                    var target = group.First().Target!;
                    var kitchenArabic = business.KitchenReceiptLang == "ar";
                    var kitchenDoc = ReceiptDocumentFactory.KitchenFromSaleItems(
                        sale, group.Select(x => x.Item).ToList(), kitchenArabic, stationName: target.StationName, prepMinutes: business.DefaultKitchenPrepMinutes);
                    await transport.SendAsync(target.Config, PrintJobBuilder.Build(kitchenDoc, target.Config, renderer), cancellationToken);
                }

                if (business.PrintBackupReceipt && PrintJobBuilder.ConfigFrom(business) is { } cashierConfig)
                {
                    var backupDoc = ReceiptDocumentFactory.BackupFromSale(sale, request.Arabic);
                    await transport.SendAsync(cashierConfig, PrintJobBuilder.Build(backupDoc, cashierConfig, renderer), cancellationToken);
                }
            }

            return Result.Success();
        }
        catch (PrinterException ex)
        {
            return Result.Failure(ex.Code);
        }
    }
}
