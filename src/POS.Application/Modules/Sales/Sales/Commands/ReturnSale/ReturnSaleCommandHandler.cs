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

namespace POS.Application.Modules.Sales.Sales.Commands.ReturnSale;

/// <summary>
/// Takes goods back in one transaction: the return record, stock for the items that go back on the shelf,
/// the cash that leaves the cashier's shift and the credit on the customer's account.
/// </summary>
public sealed class ReturnSaleCommandHandler(
    ISalesRepository sales,
    ICashRepository cash,
    ICustomersRepository customers,
    StockLedger ledger,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<ReturnSaleCommand, Result<int>>
{
    public async Task<Result<int>> Handle(ReturnSaleCommand request, CancellationToken cancellationToken)
    {
        SalesReturn? saleReturn = null;
        var result = await ConcurrencyRetry.RunAsync(unitOfWork, async () => saleReturn = await ReturnAsync(request, cancellationToken), cancellationToken);
        return result.IsSuccess && saleReturn is not null
            ? Result<int>.Success(saleReturn.Id)
            : Result<int>.FromErrors(result.Errors);
    }

    private async Task<SalesReturn> ReturnAsync(ReturnSaleCommand request, CancellationToken cancellationToken)
    {
        var sale = await sales.GetSaleAsync(request.SaleId, cancellationToken) ?? throw new DomainException(SalesErrors.NotFound);
        var userId = currentUser.UserId ?? throw new DomainException(CashErrors.UserRequired);
        var shiftId = await cash.GetOpenShiftIdForUserAsync(userId, cancellationToken) ?? throw new DomainException(CashErrors.NoOpenShift);
        var shift = await cash.GetShiftAsync(shiftId, cancellationToken) ?? throw new DomainException(CashErrors.NoOpenShift);

        var lines = request.Lines.Select(l => new ReturnLineInput(l.ProductId, l.Quantity, l.Restock)).ToList();
        var saleReturn = sale.Return(lines, request.Method, request.Reason, shift.Id, userId, currentUser.UserName);

        foreach (var item in saleReturn.Items.Where(i => i.Restock))
        {
            await ledger.ApplyAsync(item.ProductId, sale.WarehouseId, StockMovementType.SalesReturn, item.Quantity, saleReturn.Number, null, cancellationToken);
        }

        if (saleReturn.CashRefunded > 0)
        {
            shift.Record(CashMovementType.Refund, saleReturn.CashRefunded, saleReturn.Number, null, userId);
        }

        if (saleReturn.AccountCredited > 0 && sale.CustomerId is { } customerId)
        {
            customers.AddLedgerEntry(CustomerLedgerEntry.SalesReturn(customerId, saleReturn.AccountCredited, saleReturn.Number, userId));
        }

        return saleReturn;
    }
}
