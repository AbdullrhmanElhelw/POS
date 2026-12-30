using POS.Application.Common.Messaging;
using POS.Domain.Identity;
using POS.Domain.Settings;

namespace POS.Application.Modules.Printing.Commands;

/// <summary>Prints a saved sale on the configured thermal printer. <paramref name="Arabic"/> picks the receipt language.</summary>
public sealed record PrintSaleReceiptCommand(
    int SaleId,
    bool Arabic = true,
    PrinterMode? OverridePrinterMode = null,
    string? OverridePrinterTarget = null,
    bool PrintReceipt = true,
    bool PrintKitchen = true) : ICommand, IRequirePermission
{
    public string Permission => Permissions.SalesView;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.SalesCreate, Permissions.DeliveryDispatch];
}
