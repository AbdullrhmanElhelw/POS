using Microsoft.EntityFrameworkCore;
using POS.Application.Common.Paging;
using POS.Application.Modules.Sales;
using POS.Application.Modules.Sales.Sales.Queries.SearchSales;
using POS.Domain.Catalog;
using POS.Domain.Sales;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Sales;

public sealed class SalesRepository(PosDbContext db) : ISalesRepository
{
    public async Task<IReadOnlyList<Product>> GetProductsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) =>
        await db.Products.AsNoTracking()
            .Include(p => p.Unit)
            .Include(p => p.RecipeItems)
                .ThenInclude(r => r.IngredientProduct)
            .Where(p => ids.Contains(p.Id))
            .ToListAsync(cancellationToken);

    public async Task<SaleDto?> GetSaleDtoAsync(int id, CancellationToken cancellationToken)
    {
        var header = await (
            from s in db.Sales.AsNoTracking()
            where s.Id == id
            join w in db.Warehouses.AsNoTracking() on s.WarehouseId equals w.Id
            join c in db.Customers.AsNoTracking() on s.CustomerId equals c.Id into customers
            from c in customers.DefaultIfEmpty()
            select new { Sale = s, WarehouseName = w.Name, CustomerName = c == null ? null : c.Name })
            .FirstOrDefaultAsync(cancellationToken);

        if (header is null)
        {
            return null;
        }

        var sale = await db.Sales.AsNoTracking().AsSplitQuery().Include(s => s.Items).Include(s => s.Payments).Include(s => s.Returns).ThenInclude(r => r.Items).Include(s => s.VoidItems).FirstAsync(s => s.Id == id, cancellationToken);
        var items = sale.Items.OrderBy(i => i.Id)
            .Select(i => new SaleItemDto(i.ProductId, i.ProductName, i.Sku, i.UnitSymbol, i.Quantity, i.UnitPrice, i.Discount, i.LineTotal, i.ReturnedQuantity, i.Note, i.VoidedQuantity))
            .ToList();
        var voidItems = sale.VoidItems.OrderBy(v => v.Id)
            .Select(v => new SaleVoidItemDto(v.Id, v.ProductId, v.ProductName, v.Quantity, v.Amount, v.Reason, v.VoidedBy, v.VoidedAtUtc))
            .ToList();
        var totals = SaleTotals.Calculate(
            sale.Items.Select(i => new PricedLine(i.Quantity, i.UnitPrice, i.Discount, i.TaxRatePercent)),
            sale.InvoiceDiscount,
            sale.TaxRate,
            sale.ServiceChargeRate,
            taxEnabled: sale.TaxAmount > 0 || sale.TaxRate > 0);

        return new SaleDto(
            sale.Id, sale.Number, sale.CreatedAtUtc, sale.ShiftId, sale.CashierName, sale.CustomerId, header.CustomerName, header.WarehouseName,
            totals.Subtotal, totals.LineDiscounts, sale.InvoiceDiscount, sale.TaxRate, sale.TaxAmount, sale.Total, sale.ChangeGiven,
            sale.Status, sale.ReturnedTotal, items, sale.Payments.Select(p => new SalePaymentDto(p.Method, p.Amount)).ToList(),
            sale.Returns.OrderBy(r => r.Id).Select(r => new SalesReturnDto(
                r.Id, r.Number, r.CreatedAtUtc, r.UserName, r.Reason, r.Method, r.Total, r.CashRefunded, r.AccountCredited,
                r.Items.Select(i => new SalesReturnItemDto(i.ProductName, i.Quantity, i.Amount, i.Restock)).ToList())).ToList(),
            sale.ReceiptSequence, sale.OrderType, sale.TableName, sale.DeliveryZoneName, sale.DeliveryFee, sale.DeliveryAddress, sale.DriverName, sale.DispatchedAtUtc,
            sale.VoidedItemsTotal, voidItems, sale.ServiceChargeRate, sale.ServiceChargeAmount);
    }

    public async Task<PagedResult<SaleListItemDto>> SearchSalesAsync(SearchSalesQuery query, CancellationToken cancellationToken)
    {
        var rows = SaleRows();

        if (query.CustomerId is { } customerId)
        {
            rows = rows.Where(s => s.CustomerId == customerId);
        }

        if (query.OrderType is { } orderType)
        {
            rows = rows.Where(s => s.OrderType == orderType);
        }

        if (!string.IsNullOrWhiteSpace(query.Term))
        {
            var term = query.Term.Trim();
            var numTerm = term.TrimStart('#');
            var hasInt = int.TryParse(numTerm, out var numericId);
            rows = rows.Where(s =>
                s.Number.Contains(term)
                || s.ReceiptSequence.ToString().Contains(numTerm)
                || (hasInt && (s.ReceiptSequence == numericId || s.Id == numericId))
                || (s.CustomerName != null && s.CustomerName.Contains(term)));
        }

        var totalCount = await rows.CountAsync(cancellationToken);
        var items = await rows
            .OrderByDescending(s => s.CreatedAtUtc).ThenByDescending(s => s.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(s => new SaleListItemDto(s.Id, s.Number, s.CreatedAtUtc, s.CashierName, s.CustomerName, s.Total, s.CreditAmount, s.ReturnedTotal, s.IsVoided, s.ReceiptSequence, s.OrderType, s.TableName, s.DriverName))
            .ToListAsync(cancellationToken);

        return new PagedResult<SaleListItemDto>(items, totalCount, query.Page, query.PageSize);
    }

    public Task<Sale?> GetSaleAsync(int id, CancellationToken cancellationToken) =>
        db.Sales.AsSplitQuery().Include(s => s.Items).Include(s => s.Payments).Include(s => s.Returns).Include(s => s.VoidItems).FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task<int?> GetSaleIdBySubmissionAsync(Guid submissionId, CancellationToken cancellationToken) =>
        await db.Sales.AsNoTracking().Where(s => s.SubmissionId == submissionId).Select(s => (int?)s.Id).FirstOrDefaultAsync(cancellationToken);

    public async Task<int> GetNextReceiptSequenceAsync(CancellationToken cancellationToken) =>
        (await db.Sales.AsNoTracking().MaxAsync(s => (int?)s.ReceiptSequence, cancellationToken) ?? 0) + 1;

    public void AddSale(Sale sale) => db.Sales.Add(sale);

    private IQueryable<SaleRow> SaleRows() =>
        from s in db.Sales.AsNoTracking()
        join c in db.Customers.AsNoTracking() on s.CustomerId equals c.Id into customers
        from c in customers.DefaultIfEmpty()
        select new SaleRow
        {
            Id = s.Id,
            Number = s.Number,
            CreatedAtUtc = s.CreatedAtUtc,
            CashierName = s.CashierName,
            CustomerId = s.CustomerId,
            CustomerName = c == null ? null : c.Name,
            Total = s.Total,
            CreditAmount = s.Payments.Where(p => p.Method == PaymentMethod.Credit).Sum(p => (decimal?)p.Amount) ?? 0m,
            ReturnedTotal = s.Returns.Sum(r => (decimal?)r.Total) ?? 0m,
            IsVoided = s.VoidedAtUtc != null,
            ReceiptSequence = s.ReceiptSequence,
            OrderType = s.OrderType,
            TableName = s.TableName,
            DriverName = s.DriverName,
        };
}
