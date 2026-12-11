using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Settings;

namespace POS.Application.Modules.Printing.Commands;

public sealed class TestPrintCommandHandler(BusinessSettingsProvider settings, IReceiptImageRenderer renderer, IPrinterTransport transport)
    : IRequestHandler<TestPrintCommand, Result>
{
    public async Task<Result> Handle(TestPrintCommand request, CancellationToken cancellationToken)
    {
        var business = await settings.GetAsync(cancellationToken);
        var config = PrintJobBuilder.ConfigFrom(business);
        if (config is null)
        {
            return Result.Failure(PrinterException.NotConfigured);
        }

        try
        {
            var document = ReceiptDocumentFactory.Test(business, request.Arabic, DateTime.Now);
            await transport.SendAsync(config, PrintJobBuilder.Build(document, config, renderer), cancellationToken);
            return Result.Success();
        }
        catch (PrinterException ex)
        {
            return Result.Failure(ex.Code);
        }
    }
}
