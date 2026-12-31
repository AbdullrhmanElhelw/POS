using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Cash;
using POS.Application.Modules.Customers;
using POS.Application.Modules.Inventory.Stock;
using POS.Domain.Cash;
using POS.Domain.Common;
using POS.Domain.Customers;
using POS.Domain.Inventory;
using POS.Domain.Sales;

namespace POS.Application.Modules.Sales.Sales.Commands.VoidSale;

/// <summary>
/// Cancels an invoice in one transaction: the sale is marked cancelled, every line goes back to stock,
/// the cash that was kept leaves the cashier's shift and any credit on the customer's account is wiped.
/// Card money is refunded outside the drawer.
/// </summary>
public sealed class VoidSaleCommandHandler(
    ISalesRepository sales,
    ICashRepository cash,
    ICustomersRepository customers,
    StockLedger ledger,
    ISalesSettings settings,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<VoidSaleCommand, Result>
{
    public Task<Result> Handle(VoidSaleCommand request, CancellationToken cancellationToken) =>
        ConcurrencyRetry.RunAsync(unitOfWork, () => VoidAsync(request, cancellationToken), cancellationToken);

    private async Task VoidAsync(VoidSaleCommand request, CancellationToken cancellationToken)
    {
        var sale = await sales.GetSaleAsync(request.SaleId, cancellationToken) ?? throw new DomainException(SalesErrors.NotFound);
        var userId = currentUser.UserId ?? throw new DomainException(CashErrors.UserRequired);
        var business = await settings.GetAsync(cancellationToken);

        sale.Void(request.Reason, currentUser.UserName, business.RequireVoidReason);

        var products = (await sales.GetProductsAsync(sale.Items.Select(i => i.ProductId).Distinct().ToList(), cancellationToken))
            .ToDictionary(p => p.Id);

        foreach (var item in sale.Items)
        {
            if (products.TryGetValue(item.ProductId, out var product) && product.RecipeItems.Count > 0)
            {
                foreach (var ingredient in product.RecipeItems)
                {
                    await ledger.ApplyAsync(ingredient.IngredientProductId, sale.WarehouseId, StockMovementType.SalesReturn, item.Quantity * ingredient.Quantity, sale.Number, null, cancellationToken);
                }
            }
            else
            {
                await ledger.ApplyAsync(item.ProductId, sale.WarehouseId, StockMovementType.SalesReturn, item.Quantity, sale.Number, null, cancellationToken);
            }
        }

        if (sale.CashAmount > 0)
        {
            var shiftId = await cash.ResolveActiveShiftIdAsync(userId, business.WorkMode, cancellationToken) ?? throw new DomainException(CashErrors.NoOpenShift);
            var shift = await cash.GetShiftAsync(shiftId, cancellationToken) ?? throw new DomainException(CashErrors.NoOpenShift);
            shift.Record(CashMovementType.Refund, sale.CashAmount, sale.Number, null, userId);
        }

        if (sale.CreditAmount > 0 && sale.CustomerId is { } customerId)
        {
            customers.AddLedgerEntry(CustomerLedgerEntry.SalesReturn(customerId, sale.CreditAmount, sale.Number, userId));
        }
    }
}
