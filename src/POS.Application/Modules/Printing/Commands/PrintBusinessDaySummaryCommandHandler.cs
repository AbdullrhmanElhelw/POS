using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Restaurant;
using POS.Application.Modules.Settings;
using POS.Domain.Cash;
using POS.Domain.Settings;

namespace POS.Application.Modules.Printing.Commands;

public sealed class PrintBusinessDaySummaryCommandHandler(
    IExtendedPosService extendedPos,
    BusinessSettingsProvider settingsProvider,
    IReceiptImageRenderer renderer,
    IPrinterTransport transport) : IRequestHandler<PrintBusinessDaySummaryCommand, Result>
{
    public async Task<Result> Handle(PrintBusinessDaySummaryCommand request, CancellationToken cancellationToken)
    {
        var business = await settingsProvider.GetAsync(cancellationToken);
        var config = request.OverridePrinterMode is { } overrideMode
            ? (overrideMode == PrinterMode.Browser || string.IsNullOrWhiteSpace(request.OverridePrinterTarget)
                ? null
                : new PrinterConfig(overrideMode, request.OverridePrinterTarget.Trim(), business.PrinterPaperMm, business.PrinterRaster, KickDrawer: false))
            : PrintJobBuilder.ConfigFrom(business);

        if (config is null)
        {
            return Result.Failure(PrinterException.NotConfigured);
        }

        var report = await extendedPos.GetShiftReportAsync(request.ShiftId, cancellationToken);
        if (report is null)
        {
            return Result.Failure(CashErrors.ShiftNotFound);
        }

        try
        {
            var document = ReceiptDocumentFactory.FromBusinessDaySummary(
                report, request.BusinessDate, request.NextBusinessDate, business, request.Arabic);
            var job = PrintJobBuilder.Build(document, config, renderer);
            await transport.SendAsync(config, job, cancellationToken);
            return Result.Success();
        }
        catch (PrinterException ex)
        {
            return Result.Failure(ex.Code);
        }
    }
}
