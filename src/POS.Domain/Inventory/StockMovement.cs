using POS.Domain.Common;

namespace POS.Domain.Inventory;

/// <summary>
/// One line of the stock ledger. It is immutable: a mistake is fixed by a new opposite movement,
/// never by editing or deleting a row.
/// </summary>
public sealed class StockMovement
{
    public const int ReferenceMaxLength = 50;
    public const int NoteMaxLength = 500;

    private StockMovement()
    {
    }

    public long Id { get; private set; }

    public int ProductId { get; private set; }

    public int WarehouseId { get; private set; }

    public StockMovementType Type { get; private set; }

    /// <summary>Positive when stock was added, negative when it was removed.</summary>
    public decimal QuantityChange { get; private set; }

    public decimal BalanceAfter { get; private set; }

    public string? Reference { get; private set; }

    public string? Note { get; private set; }

    public Guid? CreatedByUserId { get; private set; }

    public DateTime OccurredAtUtc { get; private set; } = DateTime.UtcNow;

    internal static StockMovement Record(
        int productId,
        int warehouseId,
        StockMovementType type,
        decimal quantityChange,
        decimal balanceAfter,
        string? reference,
        string? note,
        Guid? userId) => new()
    {
        ProductId = productId,
        WarehouseId = warehouseId,
        Type = type,
        QuantityChange = quantityChange,
        BalanceAfter = balanceAfter,
        Reference = Text.Optional(reference, ReferenceMaxLength, InventoryErrors.ReferenceTooLong),
        Note = Text.Optional(note, NoteMaxLength, InventoryErrors.NoteTooLong),
        CreatedByUserId = userId,
    };
}
