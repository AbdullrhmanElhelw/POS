using System.Runtime.InteropServices;
using POS.Application.Modules.Printing;

namespace POS.Infrastructure.Printing;

/// <summary>Sends raw bytes to an installed Windows printer through the print spooler (winspool). Works for USB, network and shared printers that Windows knows by name.</summary>
internal static class WindowsRawPrinter
{
    private const int PrinterEnumLocal = 0x00000002;
    private const int PrinterEnumConnections = 0x00000004;

    public static IReadOnlyList<string> GetInstalledPrinters()
    {
        if (!OperatingSystem.IsWindows())
        {
            return [];
        }

        EnumPrinters(PrinterEnumLocal | PrinterEnumConnections, null, 4, IntPtr.Zero, 0, out var needed, out _);
        if (needed <= 0)
        {
            return [];
        }

        var buffer = Marshal.AllocHGlobal(needed);
        try
        {
            if (!EnumPrinters(PrinterEnumLocal | PrinterEnumConnections, null, 4, buffer, needed, out _, out var returned) || returned <= 0)
            {
                return [];
            }

            var structSize = Marshal.SizeOf<PrinterInfo4>();
            var names = new List<string>(returned);
            for (var i = 0; i < returned; i++)
            {
                var ptr = IntPtr.Add(buffer, i * structSize);
                var info = Marshal.PtrToStructure<PrinterInfo4>(ptr);
                if (info.pPrinterName != IntPtr.Zero)
                {
                    var name = Marshal.PtrToStringUni(info.pPrinterName);
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        names.Add(name.Trim());
                    }
                }
            }

            return names.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    public static void Send(string printerName, byte[] data)
    {
        if (!OperatingSystem.IsWindows())
        {
            throw new PrinterException(PrinterException.WindowsOnly);
        }

        if (!OpenPrinter(printerName, out var handle, IntPtr.Zero))
        {
            throw new PrinterException(PrinterException.PrinterNotFound);
        }

        try
        {
            var doc = new DocInfo { DocName = "POS receipt", DataType = "RAW" };
            if (StartDocPrinter(handle, 1, doc) == 0)
            {
                throw new PrinterException(PrinterException.WriteFailed);
            }

            try
            {
                if (!StartPagePrinter(handle))
                {
                    throw new PrinterException(PrinterException.WriteFailed);
                }

                var buffer = Marshal.AllocCoTaskMem(data.Length);
                try
                {
                    Marshal.Copy(data, 0, buffer, data.Length);
                    if (!WritePrinter(handle, buffer, data.Length, out var written) || written != data.Length)
                    {
                        throw new PrinterException(PrinterException.WriteFailed);
                    }
                }
                finally
                {
                    Marshal.FreeCoTaskMem(buffer);
                    EndPagePrinter(handle);
                }
            }
            finally
            {
                EndDocPrinter(handle);
            }
        }
        finally
        {
            ClosePrinter(handle);
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private sealed class DocInfo
    {
        [MarshalAs(UnmanagedType.LPWStr)]
        public string? DocName;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string? OutputFile;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string? DataType;
    }

    [DllImport("winspool.drv", EntryPoint = "OpenPrinterW", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool OpenPrinter(string name, out IntPtr handle, IntPtr defaults);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool ClosePrinter(IntPtr handle);

    [DllImport("winspool.drv", EntryPoint = "StartDocPrinterW", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern int StartDocPrinter(IntPtr handle, int level, [In] DocInfo info);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool EndDocPrinter(IntPtr handle);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool StartPagePrinter(IntPtr handle);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool EndPagePrinter(IntPtr handle);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct PrinterInfo4
    {
        public IntPtr pPrinterName;
        public IntPtr pServerName;
        public int Attributes;
    }

    [DllImport("winspool.drv", EntryPoint = "EnumPrintersW", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool EnumPrinters(int flags, string? name, int level, IntPtr pPrinterEnum, int cbBuf, out int pcbNeeded, out int pcReturned);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool WritePrinter(IntPtr handle, IntPtr bytes, int count, out int written);
}
