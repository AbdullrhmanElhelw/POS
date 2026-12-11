using POS.Domain.Common;

namespace POS.Domain.Inventory;

/// <summary>
/// The current quantity of one product in one warehouse. It only changes through <see cref="Apply"/>,
/// which also produces the ledger movement, so the balance and the ledger cannot disagree.
/// <see cref="Version"/> is a concurrency token: two simultaneous updates cannot both succeed.
/// </summary>
public sealed class StockBalance : Entity
{
    private StockBalance()
    {
    }

    public int ProductId { get; private set; }

    public int WarehouseId { get; private set; }

    public decimal Quantity { get; private set; }

    public long Version { get; private set; }

    public static StockBalance Open(int productId, int warehouseId) =>
        new() { ProductId = productId, WarehouseId = warehouseId };

    public StockMovement Apply(
        StockMovementType type,
        decimal quantity,
        bool allowNegativeStock,
        string? reference,
        string? note,
        Guid? userId)
    {
        if (quantity <= 0)
        {
            throw new DomainException(InventoryErrors.QuantityInvalid);
        }

        var change = type.IncreasesStock() ? quantity : -quantity;
        var newQuantity = Quantity + change;
        if (newQuantity < 0 && !allowNegativeStock)
        {
            throw new DomainException(InventoryErrors.InsufficientStock);
        }

        var movement = StockMovement.Record(ProductId, WarehouseId, type, change, newQuantity, reference, note, userId);

        Quantity = newQuantity;
        Version++;
        MarkUpdated();
        return movement;
    }
}
