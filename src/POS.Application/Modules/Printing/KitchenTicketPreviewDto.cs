namespace POS.Application.Modules.Printing;

/// <summary>Represents a rendered thermal roll ticket (per kitchen/station or backup expeditor receipt) for on-screen preview.</summary>
public sealed record KitchenTicketPreviewDto(
    string StationTitle,
    string? PrinterName,
    string? PrinterTarget,
    bool IsBackupReceipt,
    ReceiptDocument Document);
