using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Counts;

/// <summary>Persistence contract for physical stock counts.</summary>
public interface IStockCountRepository
{
    Task<IReadOnlyList<StockCountDto>> ListAsync(CancellationToken cancellationToken);

    Task<StockCountDetailDto?> GetDetailAsync(int id, CancellationToken cancellationToken);

    /// <summary>The tracked count with its lines, for changes.</summary>
    Task<StockCount?> GetAsync(int id, CancellationToken cancellationToken);

    /// <summary>Current balances of one warehouse, used as the starting point of a count.</summary>
    Task<IReadOnlyList<(int ProductId, decimal Quantity)>> GetWarehouseSnapshotAsync(int warehouseId, CancellationToken cancellationToken);

    void Add(StockCount count);
}
