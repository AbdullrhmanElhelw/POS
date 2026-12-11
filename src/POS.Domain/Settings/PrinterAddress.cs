namespace POS.Domain.Settings;

/// <summary>Parses "host:port" (port defaults to 9100, the usual raw printing port).</summary>
public static class PrinterAddress
{
    public const int DefaultPort = 9100;

    public static bool TryParse(string value, out string host, out int port)
    {
        host = string.Empty;
        port = DefaultPort;
        var text = (value ?? string.Empty).Trim();
        if (text.Length == 0 || text.Any(char.IsWhiteSpace))
        {
            return false;
        }

        var index = text.LastIndexOf(':');
        if (index < 0)
        {
            host = text;
            return true;
        }

        if (index == 0 || !int.TryParse(text[(index + 1)..], out port) || port is < 1 or > 65535)
        {
            return false;
        }

        host = text[..index];
        return true;
    }
}
