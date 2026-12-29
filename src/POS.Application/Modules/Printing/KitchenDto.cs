namespace POS.Application.Modules.Printing;

public sealed record KitchenDto(
    int Id,
    string Name,
    int? KitchenPrinterId,
    string? PrinterName,
    bool IsActive,
    IReadOnlyList<int> CategoryIds);
