using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Inventory.Counts;
using POS.Domain.Inventory;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Inventory;

public sealed class StockCountRepository(PosDbContext db) : IStockCountRepository
{
    public async Task<IReadOnlyList<StockCountDto>> ListAsync(CancellationToken cancellationToken) =>
        await (from c in db.StockCounts.AsNoTracking()
               join w in db.Warehouses.AsNoTracking() on c.WarehouseId equals w.Id
               orderby c.CreatedAtUtc descending
               select new StockCountDto(
                   c.Id, c.Reference, c.WarehouseId, w.Name, c.Note, c.Status, c.CreatedAtUtc, c.PostedAtUtc,
                   c.Lines.Count(), c.Lines.Count(l => l.CountedQuantity != null)))
            .ToListAsync(cancellationToken);

    public async Task<StockCountDetailDto?> GetDetailAsync(int id, CancellationToken cancellationToken)
    {
        var header = await (from c in db.StockCounts.AsNoTracking()
                            join w in db.Warehouses.AsNoTracking() on c.WarehouseId equals w.Id
                            where c.Id == id
                            select new StockCountDto(
                                c.Id, c.Reference, c.WarehouseId, w.Name, c.Note, c.Status, c.CreatedAtUtc, c.PostedAtUtc,
                                c.Lines.Count(), c.Lines.Count(l => l.CountedQuantity != null)))
            .FirstOrDefaultAsync(cancellationToken);
        if (header is null)
        {
            return null;
        }

        var lines = await (from l in db.StockCounts.AsNoTracking().Where(c => c.Id == id).SelectMany(c => c.Lines)
                           join p in db.Products.AsNoTracking() on l.ProductId equals p.Id
                           orderby p.Name
                           select new StockCountLineDto(p.Id, p.Name, p.Sku, l.SystemQuantity, l.CountedQuantity, l.PostedDifference))
            .ToListAsync(cancellationToken);
        return new StockCountDetailDto(header, lines);
    }

    public Task<StockCount?> GetAsync(int id, CancellationToken cancellationToken) =>
        db.StockCounts.Include(c => c.Lines).FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<(int ProductId, decimal Quantity)>> GetWarehouseSnapshotAsync(int warehouseId, CancellationToken cancellationToken)
    {
        var rows = await (from b in db.StockBalances.AsNoTracking()
                          join p in db.Products.AsNoTracking() on b.ProductId equals p.Id
                          where b.WarehouseId == warehouseId && p.IsActive
                          select new { b.ProductId, b.Quantity })
            .ToListAsync(cancellationToken);
        return rows.Select(r => (r.ProductId, r.Quantity)).ToList();
    }

    public void Add(StockCount count) => db.StockCounts.Add(count);
}
