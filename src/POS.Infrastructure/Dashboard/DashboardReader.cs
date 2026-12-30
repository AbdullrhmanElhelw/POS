using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Dashboard;
using POS.Domain.Cash;
using POS.Domain.Sales;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Dashboard;

public sealed class DashboardReader(PosDbContext db) : IDashboardReader
{
    private const int TrendDays = 7;
    private const int ListSize = 6;

    public async Task<DashboardSummaryDto> GetSummaryAsync(DateTime todayStartUtc, CancellationToken cancellationToken)
    {
        var trendStartUtc = todayStartUtc.AddDays(-(TrendDays - 1));

        var products = await db.Products.AsNoTracking().CountAsync(p => p.IsActive, cancellationToken);
        var warehouses = await db.Warehouses.AsNoTracking().CountAsync(w => w.IsActive, cancellationToken);
        var movements = await db.StockMovements.AsNoTracking().CountAsync(m => m.OccurredAtUtc >= todayStartUtc, cancellationToken);
        var expensesToday = await db.Expenses.AsNoTracking().Where(e => e.Status == POS.Domain.Expenses.ExpenseStatus.Approved && e.CreatedAtUtc >= todayStartUtc).Select(e => e.Amount).ToListAsync(cancellationToken);
        var pendingExpenses = await db.Expenses.AsNoTracking().CountAsync(e => e.Status == POS.Domain.Expenses.ExpenseStatus.Pending, cancellationToken);

        var recentSales = await db.Sales.AsNoTracking()
            .Include(s => s.Items).Include(s => s.Payments)
            .Where(s => s.VoidedAtUtc == null && s.CreatedAtUtc >= trendStartUtc)
            .ToListAsync(cancellationToken);
        var recentReturns = await db.SalesReturns.AsNoTracking()
            .Where(r => r.CreatedAtUtc >= trendStartUtc)
            .ToListAsync(cancellationToken);

        var salesToday = recentSales.Where(s => s.CreatedAtUtc >= todayStartUtc).ToList();
        var returnsToday = recentReturns.Where(r => r.CreatedAtUtc >= todayStartUtc).Sum(r => r.Total);
        var grossToday = salesToday.Sum(s => s.Total);

        var summary = new DashboardSummaryDto(
            products,
            warehouses,
            0,
            movements,
            salesToday.Count,
            grossToday,
            returnsToday,
            grossToday - returnsToday,
            GrossProfit(salesToday),
            expensesToday.Sum(),
            await InventoryValueAsync(cancellationToken),
            Trend(recentSales, recentReturns, todayStartUtc),
            PaymentMethods(salesToday),
            TopProducts(recentSales),
            [],
            await OpenShiftsAsync(cancellationToken),
            await RecentAsync(cancellationToken),
            pendingExpenses);
        return await WithLowStockAsync(summary, cancellationToken);
    }

    private async Task<DashboardSummaryDto> WithLowStockAsync(DashboardSummaryDto summary, CancellationToken cancellationToken)
    {
        var rows = await db.StockBalances.AsNoTracking()
            .Join(db.Products, b => b.ProductId, p => p.Id, (b, p) => new { b.WarehouseId, b.ProductId, b.Quantity, p.Name, p.Sku, p.IsActive, Minimum = p.MinimumStock.Value })
            .Where(r => r.IsActive && r.Quantity <= r.Minimum)
            .ToListAsync(cancellationToken);
        var warehouseNames = await db.Warehouses.AsNoTracking().ToDictionaryAsync(w => w.Id, w => w.Name, cancellationToken);

        var items = rows
            .OrderBy(r => r.Quantity - r.Minimum)
            .Take(ListSize)
            .Select(r => new LowStockItemDto(r.ProductId, r.Name, r.Sku, warehouseNames.GetValueOrDefault(r.WarehouseId, string.Empty), r.Quantity, r.Minimum))
            .ToList();
        return summary with { LowStockItems = rows.Count, LowStock = items };
    }

    private async Task<decimal> InventoryValueAsync(CancellationToken cancellationToken)
    {
        var rows = await db.StockBalances.AsNoTracking()
            .Join(db.Products, b => b.ProductId, p => p.Id, (b, p) => new { b.Quantity, Cost = p.PurchaseCost.Amount })
            .ToListAsync(cancellationToken);
        return rows.Sum(r => r.Quantity * r.Cost);
    }

    private static decimal GrossProfit(IEnumerable<Sale> sales) =>
        sales.SelectMany(s => s.Items).Sum(i =>
            i.LineTotal - i.Quantity * i.UnitCost - (i.ReturnedAmount - i.ReturnedQuantity * i.UnitCost));

    private static List<DailySalesPointDto> Trend(List<Sale> sales, List<SalesReturn> returns, DateTime todayStartUtc)
    {
        var firstDay = todayStartUtc.ToLocalTime().Date.AddDays(-(TrendDays - 1));
        return Enumerable.Range(0, TrendDays)
            .Select(offset =>
            {
                var day = firstDay.AddDays(offset);
                var daySales = sales.Where(s => s.CreatedAtUtc.ToLocalTime().Date == day).ToList();
                var dayReturns = returns.Where(r => r.CreatedAtUtc.ToLocalTime().Date == day).Sum(r => r.Total);
                return new DailySalesPointDto(day, daySales.Sum(s => s.Total) - dayReturns, daySales.Count);
            })
            .ToList();
    }

    private static List<PaymentSliceDto> PaymentMethods(List<Sale> salesToday) =>
        Enum.GetValues<PaymentMethod>()
            .Select(method => new PaymentSliceDto(
                method.ToString(),
                salesToday.SelectMany(s => s.Payments).Where(p => p.Method == method).Sum(p => p.Amount)))
            .ToList();

    private static List<TopProductDto> TopProducts(List<Sale> sales) =>
        sales.SelectMany(s => s.Items)
            .GroupBy(i => i.ProductId)
            .Select(g => new TopProductDto(
                g.First().ProductName,
                g.First().Sku,
                g.Sum(i => i.Quantity - i.ReturnedQuantity),
                g.Sum(i => i.LineTotal - i.ReturnedAmount)))
            .Where(p => p.Quantity > 0)
            .OrderByDescending(p => p.Revenue)
            .Take(ListSize)
            .ToList();

    private async Task<List<OpenShiftDto>> OpenShiftsAsync(CancellationToken cancellationToken)
    {
        var shifts = await db.CashShifts.AsNoTracking()
            .Include(s => s.Movements)
            .Where(s => s.Status == CashShiftStatus.Open)
            .ToListAsync(cancellationToken);
        var registers = await db.CashRegisters.AsNoTracking().ToDictionaryAsync(r => r.Id, r => r.Name, cancellationToken);
        return shifts
            .Select(s => new OpenShiftDto(s.Id, registers.GetValueOrDefault(s.RegisterId, string.Empty), s.CashierName, s.CreatedAtUtc, s.ExpectedAmount))
            .ToList();
    }

    private async Task<List<RecentSaleDto>> RecentAsync(CancellationToken cancellationToken)
    {
        var sales = await db.Sales.AsNoTracking()
            .Include(s => s.Returns)
            .OrderByDescending(s => s.CreatedAtUtc)
            .Take(8)
            .ToListAsync(cancellationToken);
        return sales.Select(s => new RecentSaleDto(s.Id, s.Number, s.CashierName, s.Total, s.ReturnedTotal, s.CreatedAtUtc)).ToList();
    }
}
