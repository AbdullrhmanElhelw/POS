using POS.Application.Modules.Printing;

namespace POS.UnitTests.Support;

/// <summary>Remembers what would have gone to the printer. Set <see cref="FailWith"/> to simulate a printer problem.</summary>
public sealed class FakePrinterTransport : IPrinterTransport
{
    public List<(PrinterConfig Config, byte[] Data)> Jobs { get; } = [];

    public string? FailWith { get; set; }

    public Task SendAsync(PrinterConfig config, byte[] data, CancellationToken cancellationToken)
    {
        if (FailWith is not null)
        {
            throw new PrinterException(FailWith);
        }

        Jobs.Add((config, data));
        return Task.CompletedTask;
    }
}

public sealed class FakeReceiptRenderer : IReceiptImageRenderer
{
    public RasterImage Render(ReceiptDocument document, PrinterConfig config) => new(config.Dots, 16, new byte[config.Dots / 8 * 16]);
}
