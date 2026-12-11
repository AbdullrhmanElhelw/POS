namespace POS.Application.Modules.Printing;

/// <summary>A printing failure with a stable error code the UI can translate.</summary>
public sealed class PrinterException(string code, Exception? inner = null) : Exception(code, inner)
{
    public const string NotConfigured = "Printing.NotConfigured";
    public const string WindowsOnly = "Printing.WindowsOnly";
    public const string PrinterNotFound = "Printing.PrinterNotFound";
    public const string ConnectFailed = "Printing.ConnectFailed";
    public const string SerialFailed = "Printing.SerialFailed";
    public const string WriteFailed = "Printing.WriteFailed";
    public const string RenderFailed = "Printing.RenderFailed";

    public string Code => Message;
}
