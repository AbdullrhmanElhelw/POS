using Microsoft.EntityFrameworkCore;
using POS.Application.Common.Paging;
using POS.Application.Modules.Inventory;
using POS.Application.Modules.Inventory.Stock;
using POS.Application.Modules.Inventory.Stock.Queries.SearchStockBalances;
using POS.Application.Modules.Inventory.Stock.Queries.SearchStockMovements;
using POS.Application.Modules.Inventory.Warehouses;
using POS.Domain.Inventory;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Inventory;

public sealed class InventoryRepository(PosDbContext db) : IInventoryRepository
{
    public Task<Warehouse?> GetWarehouseAsync(int id, CancellationToken cancellationToken) =>
        db.Warehouses.FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

    public Task<WarehouseDto?> GetWarehouseDtoAsync(int id, CancellationToken cancellationToken) =>
        db.Warehouses.AsNoTracking().Where(w => w.Id == id)
            .Select(w => new WarehouseDto(w.Id, w.Name, w.Code, w.IsActive))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<WarehouseDto>> ListWarehousesAsync(bool includeInactive, CancellationToken cancellationToken) =>
        await db.Warehouses.AsNoTracking()
            .Where(w => includeInactive || w.IsActive)
            .OrderBy(w => w.Name)
            .Select(w => new WarehouseDto(w.Id, w.Name, w.Code, w.IsActive))
            .ToListAsync(cancellationToken);

    public Task<bool> WarehouseCodeExistsAsync(string code, int? excludeWarehouseId, CancellationToken cancellationToken) =>
        db.Warehouses.AnyAsync(w => w.Code == code && w.Id != excludeWarehouseId, cancellationToken);

    public Task<bool> ProductExistsAsync(int productId, CancellationToken cancellationToken) =>
        db.Products.AnyAsync(p => p.Id == productId, cancellationToken);

    public Task<StockBalance?> GetBalanceAsync(int productId, int warehouseId, CancellationToken cancellationToken) =>
        db.StockBalances.FirstOrDefaultAsync(b => b.ProductId == productId && b.WarehouseId == warehouseId, cancellationToken);

    public async Task<IReadOnlyDictionary<int, decimal>> GetQuantitiesAsync(int warehouseId, IReadOnlyCollection<int> productIds, CancellationToken cancellationToken) =>
        await db.StockBalances.AsNoTracking()
            .Where(b => b.WarehouseId == warehouseId && productIds.Contains(b.ProductId))
            .ToDictionaryAsync(b => b.ProductId, b => b.Quantity, cancellationToken);

    public async Task<IReadOnlyList<(string Warehouse, decimal Quantity)>> GetStockInOtherWarehousesAsync(int productId, int excludedWarehouseId, CancellationToken cancellationToken)
    {
        var rows = await (
            from b in db.StockBalances.AsNoTracking()
            join w in db.Warehouses.AsNoTracking() on b.WarehouseId equals w.Id
            where b.ProductId == productId && b.WarehouseId != excludedWarehouseId && b.Quantity > 0
            orderby b.Quantity descending
            select new { w.Name, b.Quantity }).Take(3).ToListAsync(cancellationToken);
        return rows.Select(r => (r.Name, r.Quantity)).ToList();
    }

    public async Task<PagedResult<StockBalanceDto>> SearchBalancesAsync(SearchStockBalancesQuery query, CancellationToken cancellationToken)
    {
        var rows =
            from b in db.StockBalances.AsNoTracking()
            join p in db.Products.AsNoTracking() on b.ProductId equals p.Id
            join w in db.Warehouses.AsNoTracking() on b.WarehouseId equals w.Id
            select new { Balance = b, Product = p, Warehouse = w };

        if (query.WarehouseId is { } warehouseId)
        {
            rows = rows.Where(r => r.Warehouse.Id == warehouseId);
        }

        if (query.Term is { } term)
        {
            rows = rows.Where(r => r.Product.Name.Contains(term) || r.Product.Sku.Contains(term));
        }

        if (query.LowStockOnly)
        {
            rows = rows.Where(r => r.Balance.Quantity <= r.Product.MinimumStock.Value);
        }

        var totalCount = await rows.CountAsync(cancellationToken);

        var sorted = query.SortBy switch
        {
            StockBalanceSortField.Warehouse => query.SortDescending ? rows.OrderByDescending(r => r.Warehouse.Name) : rows.OrderBy(r => r.Warehouse.Name),
            StockBalanceSortField.Quantity => query.SortDescending ? rows.OrderByDescending(r => r.Balance.Quantity) : rows.OrderBy(r => r.Balance.Quantity),
            _ => query.SortDescending ? rows.OrderByDescending(r => r.Product.Name) : rows.OrderBy(r => r.Product.Name),
        };

        var items = await sorted
            .ThenBy(r => r.Balance.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(r => new StockBalanceDto(
                r.Product.Id,
                r.Product.Name,
                r.Product.Sku,
                r.Product.Unit!.Symbol,
                r.Warehouse.Id,
                r.Warehouse.Name,
                r.Balance.Quantity,
                r.Product.MinimumStock.Value))
            .ToListAsync(cancellationToken);

        return new PagedResult<StockBalanceDto>(items, totalCount, query.Page, query.PageSize);
    }

    public async Task<PagedResult<StockMovementDto>> SearchMovementsAsync(SearchStockMovementsQuery query, CancellationToken cancellationToken)
    {
        var rows =
            from m in db.StockMovements.AsNoTracking()
            join p in db.Products.AsNoTracking() on m.ProductId equals p.Id
            join w in db.Warehouses.AsNoTracking() on m.WarehouseId equals w.Id
            select new { Movement = m, Product = p, Warehouse = w };

        if (query.WarehouseId is { } warehouseId)
        {
            rows = rows.Where(r => r.Warehouse.Id == warehouseId);
        }

        if (query.Type is { } type)
        {
            rows = rows.Where(r => r.Movement.Type == type);
        }

        if (query.Term is { } term)
        {
            rows = rows.Where(r => r.Product.Name.Contains(term) || r.Product.Sku.Contains(term));
        }

        var totalCount = await rows.CountAsync(cancellationToken);

        var items = await rows
            .OrderByDescending(r => r.Movement.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(r => new StockMovementDto(
                r.Movement.Id,
                r.Movement.OccurredAtUtc,
                r.Product.Id,
                r.Product.Name,
                r.Product.Sku,
                r.Warehouse.Id,
                r.Warehouse.Name,
                r.Movement.Type,
                r.Movement.QuantityChange,
                r.Movement.BalanceAfter,
                r.Movement.Reference,
                r.Movement.Note))
            .ToListAsync(cancellationToken);

        return new PagedResult<StockMovementDto>(items, totalCount, query.Page, query.PageSize);
    }

    public void AddWarehouse(Warehouse warehouse) => db.Warehouses.Add(warehouse);

    public void AddBalance(StockBalance balance) => db.StockBalances.Add(balance);

    public void AddMovement(StockMovement movement) => db.StockMovements.Add(movement);
}
