using POS.Domain.Common;

namespace POS.Domain.Purchasing;

/// <summary>
/// A purchase order and the rules of its life: draft, approved, received in one or more deliveries, or cancelled.
/// Receiving creates a <see cref="GoodsReceipt"/>; the order itself never touches stock.
/// </summary>
public sealed class PurchaseOrder : Entity
{
    public const int NumberMaxLength = 30;
    public const int NotesMaxLength = 500;

    private readonly List<PurchaseOrderItem> _items = [];

    private PurchaseOrder()
    {
    }

    public string Number { get; private set; } = string.Empty;

    public int SupplierId { get; private set; }

    public int WarehouseId { get; private set; }

    public PurchaseOrderStatus Status { get; private set; } = PurchaseOrderStatus.Draft;

    public string? Notes { get; private set; }

    /// <summary>Concurrency token: two people cannot change the same order at once without one of them retrying.</summary>
    public long Version { get; private set; }

    public Guid? CreatedByUserId { get; private set; }

    public IReadOnlyList<PurchaseOrderItem> Items => _items;

    public decimal Total => _items.Sum(i => i.LineTotal);

    public static PurchaseOrder Create(int supplierId, int warehouseId, IEnumerable<PurchaseLine> lines, string? notes, Guid? userId)
    {
        var order = new PurchaseOrder
        {
            Number = $"PO-{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            SupplierId = supplierId,
            WarehouseId = warehouseId,
            Notes = Text.Optional(notes, NotesMaxLength, PurchasingErrors.OrderNotesTooLong),
            CreatedByUserId = userId,
        };

        foreach (var line in lines)
        {
            if (order._items.Any(i => i.ProductId == line.ProductId))
            {
                throw new DomainException(PurchasingErrors.OrderDuplicateProduct);
            }

            order._items.Add(PurchaseOrderItem.Create(line));
        }

        if (order._items.Count == 0)
        {
            throw new DomainException(PurchasingErrors.OrderNeedsLines);
        }

        return order;
    }

    public void Approve()
    {
        EnsureStatus(PurchaseOrderStatus.Draft);
        Status = PurchaseOrderStatus.Approved;
        Touch();
    }

    /// <summary>Only an order with nothing received can be cancelled.</summary>
    public void Cancel()
    {
        if (Status is not (PurchaseOrderStatus.Draft or PurchaseOrderStatus.Approved))
        {
            throw new DomainException(PurchasingErrors.OrderWrongStatus);
        }

        Status = PurchaseOrderStatus.Cancelled;
        Touch();
    }

    public GoodsReceipt Receive(IReadOnlyCollection<ReceivedLine> lines, string? supplierInvoiceNumber, Guid? userId)
    {
        if (Status is not (PurchaseOrderStatus.Approved or PurchaseOrderStatus.PartiallyReceived))
        {
            throw new DomainException(PurchasingErrors.OrderWrongStatus);
        }

        var received = lines.Where(l => l.Quantity > 0).ToList();
        if (received.Count == 0)
        {
            throw new DomainException(PurchasingErrors.ReceiveNothing);
        }

        var receiptLines = new List<GoodsReceiptLine>();
        foreach (var line in received)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == line.ProductId)
                ?? throw new DomainException(PurchasingErrors.ReceiveUnknownProduct);
            item.Receive(line.Quantity);
            receiptLines.Add(new GoodsReceiptLine(item.ProductId, line.Quantity, item.UnitCost));
        }

        Status = _items.All(i => i.RemainingQuantity == 0) ? PurchaseOrderStatus.Received : PurchaseOrderStatus.PartiallyReceived;
        Touch();

        return GoodsReceipt.Create(this, receiptLines, supplierInvoiceNumber, userId);
    }

    private void Touch()
    {
        Version++;
        MarkUpdated();
    }

    private void EnsureStatus(PurchaseOrderStatus expected)
    {
        if (Status != expected)
        {
            throw new DomainException(PurchasingErrors.OrderWrongStatus);
        }
    }
}
