using System.IO.Ports;
using System.Net.Sockets;
using POS.Application.Modules.Printing;
using POS.Domain.Settings;

namespace POS.Infrastructure.Printing;

/// <summary>Delivers ESC/POS bytes from the server to the printer: Windows spooler, TCP port 9100, or a serial port.</summary>
public sealed class PrinterTransport : IPrinterTransport
{
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(5);

    public async Task SendAsync(PrinterConfig config, byte[] data, CancellationToken cancellationToken)
    {
        switch (config.Mode)
        {
            case PrinterMode.Windows:
                await Task.Run(() => WindowsRawPrinter.Send(config.Target, data), cancellationToken);
                break;
            case PrinterMode.Network:
                await SendNetworkAsync(config.Target, data, cancellationToken);
                break;
            case PrinterMode.Serial:
                await Task.Run(() => SendSerial(config.Target, data), cancellationToken);
                break;
            default:
                throw new PrinterException(PrinterException.NotConfigured);
        }
    }

    private static async Task SendNetworkAsync(string target, byte[] data, CancellationToken cancellationToken)
    {
        if (!PrinterAddress.TryParse(target, out var host, out var port))
        {
            throw new PrinterException(PrinterException.NotConfigured);
        }

        try
        {
            using var client = new TcpClient();
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(ConnectTimeout);
            await client.ConnectAsync(host, port, timeout.Token);
            await using var stream = client.GetStream();
            await stream.WriteAsync(data, cancellationToken);
            await stream.FlushAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is SocketException or OperationCanceledException or IOException)
        {
            throw new PrinterException(PrinterException.ConnectFailed, ex);
        }
    }

    /// <summary>Target is a port name, optionally with a baud rate: "COM3" or "COM3:115200". Default 9600.</summary>
    private static void SendSerial(string target, byte[] data)
    {
        var parts = target.Split(':', 2);
        var baud = parts.Length == 2 && int.TryParse(parts[1], out var parsed) ? parsed : 9600;
        try
        {
            using var port = new SerialPort(parts[0].Trim(), baud) { WriteTimeout = 10_000 };
            port.Open();
            port.Write(data, 0, data.Length);
            port.BaseStream.Flush();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or TimeoutException or ArgumentException)
        {
            throw new PrinterException(PrinterException.SerialFailed, ex);
        }
    }
}
