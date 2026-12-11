using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Reports;
using POS.Domain.Sales;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Reports;

public sealed class ReportsRepository(PosDbContext db) : IReportsRepository
{
    private const int TopCount = 10;

    public async Task<SalesReportDto> GetSalesReportAsync(DateTime from, DateTime to, CancellationToken cancellationToken)
    {
        var (startUtc, endUtc) = Range(from, to);
        var sales = await db.Sales.AsNoTracking()
            .Where(s => s.VoidedAtUtc == null && s.CreatedAtUtc >= startUtc && s.CreatedAtUtc < endUtc)
            .Select(s => new
            {
                s.CreatedAtUtc,
                s.Total,
                s.TaxAmount,
                Returned = s.Returns.Sum(r => (decimal?)r.Total) ?? 0m,
                Cash = s.Payments.Where(p => p.Method == PaymentMethod.Cash).Sum(p => (decimal?)p.Amount) ?? 0m,
                Card = s.Payments.Where(p => p.Method == PaymentMethod.Card).Sum(p => (decimal?)p.Amount) ?? 0m,
                Credit = s.Payments.Where(p => p.Method == PaymentMethod.Credit).Sum(p => (decimal?)p.Amount) ?? 0m,
            })
            .ToListAsync(cancellationToken);

        var daily = sales
            .GroupBy(s => s.CreatedAtUtc.ToLocalTime().Date)
            .OrderBy(g => g.Key)
            .Select(g => new DailySalesDto(g.Key, g.Count(), g.Sum(s => s.Total)))
            .ToList();

        var items = await db.SaleItems.AsNoTracking()
            .Where(i => db.Sales.Any(s => s.Id == EF.Property<int>(i, "SaleId") && s.VoidedAtUtc == null && s.CreatedAtUtc >= startUtc && s.CreatedAtUtc < endUtc))
            .Select(i => new { i.ProductId, i.ProductName, i.Sku, i.Quantity, i.ReturnedQuantity, i.UnitPrice, i.Discount })
            .ToListAsync(cancellationToken);

        var top = items
            .GroupBy(i => new { i.ProductId, i.ProductName, i.Sku })
            .Select(g => new TopProductDto(
                g.Key.ProductName, g.Key.Sku, g.Sum(i => i.Quantity - i.ReturnedQuantity),
                g.Sum(i => i.Quantity == 0 ? 0 : (i.Quantity * i.UnitPrice - i.Discount) * (i.Quantity - i.ReturnedQuantity) / i.Quantity)))
            .OrderByDescending(p => p.Revenue)
            .Take(TopCount)
            .ToList();

        return new SalesReportDto(
            from, to, sales.Count, sales.Sum(s => s.Total), sales.Sum(s => s.Returned), sales.Sum(s => s.TaxAmount),
            sales.Sum(s => s.Cash), sales.Sum(s => s.Card), sales.Sum(s => s.Credit), daily, top);
    }

    public async Task<ProfitReportDto> GetProfitReportAsync(DateTime from, DateTime to, CancellationToken cancellationToken)
    {
        var (startUtc, endUtc) = Range(from, to);
        var sales = await db.Sales.AsNoTracking()
            .Where(s => s.VoidedAtUtc == null && s.CreatedAtUtc >= startUtc && s.CreatedAtUtc < endUtc)
            .Select(s => new { s.Total, s.TaxAmount, Returned = s.Returns.Sum(r => (decimal?)r.Total) ?? 0m })
            .ToListAsync(cancellationToken);

        var revenue = sales.Sum(s =>
        {
            var net = s.Total - s.Returned;
            return s.Total == 0 ? 0 : net - s.TaxAmount * net / s.Total;
        });

        var items = await db.SaleItems.AsNoTracking()
            .Where(i => db.Sales.Any(s => s.Id == EF.Property<int>(i, "SaleId") && s.VoidedAtUtc == null && s.CreatedAtUtc >= startUtc && s.CreatedAtUtc < endUtc))
            .Select(i => new { i.UnitCost, i.Quantity, i.ReturnedQuantity })
            .ToListAsync(cancellationToken);
        var cost = items.Sum(i => i.UnitCost * (i.Quantity - i.ReturnedQuantity));

        var expenses = await db.Expenses.AsNoTracking()
            .Where(e => e.Status == POS.Domain.Expenses.ExpenseStatus.Approved && e.ExpenseDate >= from.Date && e.ExpenseDate <= to.Date)
            .SumAsync(e => (decimal?)e.Amount, cancellationToken) ?? 0m;

        return new ProfitReportDto(from, to, decimal.Round(revenue, 2), decimal.Round(cost, 2), expenses);
    }

    public async Task<StockReportDto> GetStockReportAsync(CancellationToken cancellationToken)
    {
        var rows = await (
            from b in db.StockBalances.AsNoTracking()
            join p in db.Products.AsNoTracking() on b.ProductId equals p.Id
            where p.IsActive
            select new { p.Id, p.Name, p.Sku, b.Quantity, Cost = p.PurchaseCost.Amount, Minimum = p.MinimumStock.Value })
            .ToListAsync(cancellationToken);

        var items = rows
            .GroupBy(r => new { r.Id, r.Name, r.Sku, r.Cost, r.Minimum })
            .Select(g => new StockValueDto(g.Key.Name, g.Key.Sku, g.Sum(r => r.Quantity), g.Key.Cost, g.Sum(r => r.Quantity) * g.Key.Cost, g.Key.Minimum))
            .OrderBy(i => i.ProductName)
            .ToList();

        return new StockReportDto(items, items.Sum(i => i.Value));
    }

    public async Task<BalancesReportDto> GetBalancesReportAsync(CancellationToken cancellationToken)
    {
        var debtors = await db.CustomerLedgerEntries.AsNoTracking()
            .GroupBy(e => e.CustomerId)
            .Select(g => new { CustomerId = g.Key, Balance = g.Sum(e => e.Amount) })
            .Where(x => x.Balance != 0)
            .ToListAsync(cancellationToken);
        var customerNames = await db.Customers.AsNoTracking().ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken);
        var topDebtors = debtors
            .Where(d => d.Balance > 0)
            .OrderByDescending(d => d.Balance)
            .Take(TopCount)
            .Select(d => new BalanceLineDto(customerNames.GetValueOrDefault(d.CustomerId, string.Empty), d.Balance))
            .ToList();

        var received = await db.GoodsReceipts.AsNoTracking().GroupBy(r => r.SupplierId).Select(g => new { Id = g.Key, Amount = g.Sum(r => r.Total) }).ToListAsync(cancellationToken);
        var paid = await db.SupplierPayments.AsNoTracking().GroupBy(p => p.SupplierId).Select(g => new { Id = g.Key, Amount = g.Sum(p => p.Amount) }).ToListAsync(cancellationToken);
        var returned = await db.PurchaseReturns.AsNoTracking().GroupBy(r => r.SupplierId).Select(g => new { Id = g.Key, Amount = g.Sum(r => r.Total) }).ToListAsync(cancellationToken);
        var supplierNames = await db.Suppliers.AsNoTracking().ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        var payables = supplierNames.Keys
            .Select(id => new BalanceLineDto(
                supplierNames[id],
                received.Where(r => r.Id == id).Sum(r => r.Amount) - paid.Where(p => p.Id == id).Sum(p => p.Amount) - returned.Where(r => r.Id == id).Sum(r => r.Amount)))
            .ToList();

        return new BalancesReportDto(
            debtors.Sum(d => d.Balance),
            payables.Sum(p => p.Amount),
            topDebtors,
            payables.Where(p => p.Amount > 0).OrderByDescending(p => p.Amount).Take(TopCount).ToList());
    }

    /// <summary>Turns two local calendar days into the UTC window that contains them completely.</summary>
    private static (DateTime StartUtc, DateTime EndUtc) Range(DateTime from, DateTime to) =>
        (DateTime.SpecifyKind(from.Date, DateTimeKind.Local).ToUniversalTime(),
         DateTime.SpecifyKind(to.Date.AddDays(1), DateTimeKind.Local).ToUniversalTime());
}
