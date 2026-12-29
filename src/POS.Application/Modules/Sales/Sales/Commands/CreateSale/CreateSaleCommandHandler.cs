using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Cash;
using POS.Application.Modules.Customers;
using POS.Application.Modules.Inventory;
using POS.Application.Modules.Inventory.Stock;
using POS.Domain.Cash;
using POS.Domain.Common;
using POS.Domain.Customers;
using POS.Domain.Identity;
using POS.Domain.Inventory;
using POS.Domain.Sales;

namespace POS.Application.Modules.Sales.Sales.Commands.CreateSale;

/// <summary>
/// Completes a sale in one transaction: the invoice, the stock issue, the cash that went into the cashier's shift
/// and the part left on the customer's account. If another user changes the same stock or shift at the same moment,
/// everything is reloaded and the checks run again.
/// </summary>
public sealed class CreateSaleCommandHandler(
    ISalesRepository sales,
    ICashRepository cash,
    ICustomersRepository customers,
    IInventoryRepository inventory,
    StockLedger ledger,
    ISalesSettings settings,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<CreateSaleCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
    {
        if (request.SubmissionId is { } submissionId && await sales.GetSaleIdBySubmissionAsync(submissionId, cancellationToken) is { } existingId)
        {
            return Result<int>.Success(existingId);
        }

        Sale? completed = null;
        var result = await ConcurrencyRetry.RunAsync(unitOfWork, async () => completed = await CompleteAsync(request, cancellationToken), cancellationToken);
        return result.IsSuccess && completed is not null
            ? Result<int>.Success(completed.Id)
            : Result<int>.FromErrors(result.Errors);
    }

    private async Task<Sale> CompleteAsync(CreateSaleCommand request, CancellationToken cancellationToken)
    {
        EnsureAllowed(request);

        var userId = currentUser.UserId ?? throw new DomainException(CashErrors.UserRequired);
        var shiftId = await cash.GetOpenShiftIdForUserAsync(userId, cancellationToken)
            ?? throw new DomainException(CashErrors.NoOpenShift);
        var shift = await cash.GetShiftAsync(shiftId, cancellationToken) ?? throw new DomainException(CashErrors.NoOpenShift);

        var warehouse = await inventory.GetWarehouseAsync(request.WarehouseId, cancellationToken)
            ?? throw new DomainException(InventoryErrors.WarehouseNotFound);
        if (!warehouse.IsActive)
        {
            throw new DomainException(InventoryErrors.WarehouseInactive);
        }

        var customer = request.CustomerId is { } customerId
            ? await customers.GetCustomerAsync(customerId, cancellationToken) ?? throw new DomainException(CustomerErrors.NotFound)
            : null;

        var business = await settings.GetAsync(cancellationToken);
        var lines = await BuildLinesAsync(request, business.ActivePriceTier, cancellationToken);
        var sale = Sale.Create(
            shift.Id, userId, currentUser.UserName, customer?.Id, warehouse.Id, lines, request.InvoiceDiscount, business.TaxRatePercent,
            new SaleTender(request.CashTendered, request.CardAmount, request.CreditAmount), business.InvoicePrefix, business.MaxDiscountPercent, request.DeliveryFee);

        sale.SetReceiptSequence(await sales.GetNextReceiptSequenceAsync(cancellationToken));
        sale.SetOrderContext(request.OrderType, request.TableId, request.TableName, request.DeliveryZoneId, request.DeliveryZoneName, request.DeliveryAddress);

        if (request.SubmissionId is { } key)
        {
            sale.TagSubmission(key);
        }

        if (!business.AllowNegativeStock)
        {
            await EnsureStockAsync(sale, warehouse, cancellationToken);
        }

        sales.AddSale(sale);

        foreach (var item in sale.Items)
        {
            await ledger.ApplyAsync(item.ProductId, warehouse.Id, StockMovementType.SalesIssue, item.Quantity, sale.Number, null, cancellationToken);
        }

        if (sale.CashAmount > 0)
        {
            shift.Record(CashMovementType.Sale, sale.CashAmount, sale.Number, null, userId);
        }

        if (sale.CreditAmount > 0 && customer is not null)
        {
            var balance = await customers.GetBalanceAsync(customer.Id, cancellationToken);
            customer.EnsureCanOwe(balance, sale.CreditAmount);
            customers.AddLedgerEntry(CustomerLedgerEntry.CreditSale(customer.Id, sale.CreditAmount, sale.Number, userId));
        }

        return sale;
    }

    /// <summary>Checks the stock of the chosen warehouse first so the error can say what is missing and where the stock actually is.</summary>
    private async Task EnsureStockAsync(Sale sale, Warehouse warehouse, CancellationToken cancellationToken)
    {
        var required = sale.Items.GroupBy(i => i.ProductId).ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));
        var onHand = await inventory.GetQuantitiesAsync(warehouse.Id, required.Keys.ToList(), cancellationToken);
        foreach (var (productId, quantity) in required)
        {
            var available = onHand.GetValueOrDefault(productId);
            if (available >= quantity)
            {
                continue;
            }

            var name = sale.Items.First(i => i.ProductId == productId).ProductName;
            var elsewhere = await inventory.GetStockInOtherWarehousesAsync(productId, warehouse.Id, cancellationToken);
            throw new DomainException(elsewhere.Count > 0
                ? InventoryErrors.InsufficientStockDetail(name, warehouse.Name, available, quantity, elsewhere[0].Warehouse, elsewhere[0].Quantity)
                : InventoryErrors.InsufficientStockDetail(name, warehouse.Name, available, quantity));
        }
    }

    private void EnsureAllowed(CreateSaleCommand request)
    {
        var hasDiscount = request.InvoiceDiscount > 0 || request.Lines.Any(l => l.Discount > 0);
        if (hasDiscount && !currentUser.HasPermission(Permissions.SalesApplyDiscount))
        {
            throw new DomainException(SalesErrors.DiscountNotAllowed);
        }

        if (request.CreditAmount > 0 && !currentUser.HasPermission(Permissions.SalesCredit))
        {
            throw new DomainException(SalesErrors.CreditNotAllowed);
        }
    }

    private async Task<IReadOnlyList<SaleLineInput>> BuildLinesAsync(
        CreateSaleCommand request,
        POS.Domain.Catalog.PriceTier priceTier,
        CancellationToken cancellationToken)
    {
        var products = (await sales.GetProductsAsync(request.Lines.Select(l => l.ProductId).Distinct().ToList(), cancellationToken))
            .ToDictionary(p => p.Id);

        var lines = new List<SaleLineInput>();
        foreach (var line in request.Lines)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
            {
                throw new DomainException(SalesErrors.ProductNotFound);
            }

            if (!product.IsActive)
            {
                throw new DomainException(SalesErrors.ProductInactive);
            }

            if (line.Discount > 0 && !product.DiscountAllowed)
            {
                throw new DomainException(SalesErrors.ProductDiscountNotAllowed);
            }

            lines.Add(new SaleLineInput(
                product.Id, product.Name, product.Sku, product.Unit?.Symbol ?? string.Empty,
                line.Quantity, product.GetSellingPrice(priceTier), product.PurchaseCost.Amount, line.Discount, product.TaxRatePercent, line.Note));
        }

        return lines;
    }
}
