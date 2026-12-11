using POS.Domain.Common;

namespace POS.Domain.Purchasing;

/// <summary>Goods sent back to a supplier. Its total lowers what the business owes the supplier. It is never edited afterwards.</summary>
public sealed class PurchaseReturn : Entity
{
    public const int ReasonMaxLength = 200;

    private readonly List<PurchaseReturnItem> _items = [];

    private PurchaseReturn()
    {
    }

    public string Number { get; private set; } = string.Empty;

    public int SupplierId { get; private set; }

    public int WarehouseId { get; private set; }

    public string? Reason { get; private set; }

    public decimal Total { get; private set; }

    public Guid? UserId { get; private set; }

    public IReadOnlyList<PurchaseReturnItem> Items => _items;

    public static PurchaseReturn Create(int supplierId, int warehouseId, IReadOnlyList<PurchaseReturnLine> lines, string? reason, Guid? userId)
    {
        if (lines.Count == 0)
        {
            throw new DomainException(PurchasingErrors.ReturnLinesRequired);
        }

        if (lines.Select(l => l.ProductId).Distinct().Count() != lines.Count)
        {
            throw new DomainException(PurchasingErrors.ReturnDuplicateProduct);
        }

        var result = new PurchaseReturn
        {
            Number = $"PR-{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            SupplierId = supplierId,
            WarehouseId = warehouseId,
            Reason = Text.Optional(reason, ReasonMaxLength, PurchasingErrors.ReturnReasonTooLong),
            UserId = userId,
        };

        result._items.AddRange(lines.Select(PurchaseReturnItem.From));
        result.Total = result._items.Sum(i => i.LineTotal);
        return result;
    }
}
