namespace POS.Domain.Settings;

/// <summary>How receipts reach a thermal printer. Browser means the normal browser print dialog.</summary>
public enum PrinterMode
{
    Browser = 0,
    Windows = 1,
    Network = 2,
    Serial = 3,
}
