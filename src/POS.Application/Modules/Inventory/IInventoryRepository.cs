using POS.Application.Common.Paging;
using POS.Application.Modules.Inventory.Stock;
using POS.Application.Modules.Inventory.Stock.Queries.SearchStockBalances;
using POS.Application.Modules.Inventory.Stock.Queries.SearchStockMovements;
using POS.Application.Modules.Inventory.Warehouses;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory;

/// <summary>Persistence contract owned by the Inventory module and implemented by Infrastructure.</summary>
public interface IInventoryRepository
{
    Task<Warehouse?> GetWarehouseAsync(int id, CancellationToken cancellationToken);

    Task<WarehouseDto?> GetWarehouseDtoAsync(int id, CancellationToken cancellationToken);

    Task<IReadOnlyList<WarehouseDto>> ListWarehousesAsync(bool includeInactive, CancellationToken cancellationToken);

    Task<bool> WarehouseCodeExistsAsync(string code, int? excludeWarehouseId, CancellationToken cancellationToken);

    Task<bool> ProductExistsAsync(int productId, CancellationToken cancellationToken);

    Task<StockBalance?> GetBalanceAsync(int productId, int warehouseId, CancellationToken cancellationToken);

    /// <summary>Quantity on hand per product in one warehouse; products with no balance row are missing from the result.</summary>
    Task<IReadOnlyDictionary<int, decimal>> GetQuantitiesAsync(int warehouseId, IReadOnlyCollection<int> productIds, CancellationToken cancellationToken);

    /// <summary>Other warehouses that hold stock of the product, largest first.</summary>
    Task<IReadOnlyList<(string Warehouse, decimal Quantity)>> GetStockInOtherWarehousesAsync(int productId, int excludedWarehouseId, CancellationToken cancellationToken);

    Task<PagedResult<StockBalanceDto>> SearchBalancesAsync(SearchStockBalancesQuery query, CancellationToken cancellationToken);

    Task<PagedResult<StockMovementDto>> SearchMovementsAsync(SearchStockMovementsQuery query, CancellationToken cancellationToken);

    void AddWarehouse(Warehouse warehouse);

    void AddBalance(StockBalance balance);

    void AddMovement(StockMovement movement);
}
