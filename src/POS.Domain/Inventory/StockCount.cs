using POS.Domain.Common;

namespace POS.Domain.Inventory;

/// <summary>
/// A physical stock count for one warehouse. While it is a draft the counted quantities can change;
/// posting turns the differences into stock adjustments and locks the count.
/// </summary>
public sealed class StockCount : Entity
{
    public const int ReferenceMaxLength = 50;
    public const int NoteMaxLength = 500;

    private readonly List<StockCountLine> _lines = [];

    private StockCount()
    {
    }

    public string Reference { get; private set; } = string.Empty;

    public int WarehouseId { get; private set; }

    public string? Note { get; private set; }

    public StockCountStatus Status { get; private set; } = StockCountStatus.Draft;

    public DateTime? PostedAtUtc { get; private set; }

    public IReadOnlyList<StockCountLine> Lines => _lines;

    public static StockCount Start(string reference, int warehouseId, string? note, IEnumerable<(int ProductId, decimal Quantity)> snapshot)
    {
        if (warehouseId <= 0)
        {
            throw new DomainException(InventoryErrors.WarehouseNotFound);
        }

        var count = new StockCount
        {
            Reference = Text.Required(reference, ReferenceMaxLength, InventoryErrors.ReferenceTooLong, InventoryErrors.ReferenceTooLong),
            WarehouseId = warehouseId,
            Note = Text.Optional(note, NoteMaxLength, InventoryErrors.NoteTooLong),
        };
        count._lines.AddRange(snapshot.Select(s => StockCountLine.Create(s.ProductId, s.Quantity)));
        return count;
    }

    public void SetCounted(int productId, decimal? counted)
    {
        EnsureDraft();
        var line = _lines.FirstOrDefault(l => l.ProductId == productId)
            ?? throw new DomainException(InventoryErrors.ProductNotFound);
        line.SetCounted(counted);
        MarkUpdated();
    }

    /// <summary>Locks the count. Call it after the stock adjustments for every counted line were queued.</summary>
    public void MarkPosted(IReadOnlyDictionary<int, decimal> postedDifferences)
    {
        EnsureDraft();
        foreach (var line in _lines.Where(l => l.CountedQuantity is not null))
        {
            line.MarkPosted(postedDifferences.GetValueOrDefault(line.ProductId));
        }

        Status = StockCountStatus.Posted;
        PostedAtUtc = DateTime.UtcNow;
        MarkUpdated();
    }

    private void EnsureDraft()
    {
        if (Status != StockCountStatus.Draft)
        {
            throw new DomainException(InventoryErrors.CountAlreadyPosted);
        }
    }
}
