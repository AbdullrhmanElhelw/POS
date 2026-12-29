namespace POS.Application.Modules.Printing;

public sealed record ProductPrinterRouteDto(
    int ProductId,
    string ProductName,
    string CategoryName,
    int? KitchenPrinterId,
    string? PrinterName);
