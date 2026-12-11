using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Printing.Commands;

/// <summary>Prints a saved sale on the configured thermal printer. <paramref name="Arabic"/> picks the receipt language.</summary>
public sealed record PrintSaleReceiptCommand(int SaleId, bool Arabic = true) : ICommand, IRequirePermission
{
    public string Permission => Permissions.SalesView;
}
