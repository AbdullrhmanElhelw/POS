using POS.Domain.Common;

namespace POS.Domain.Purchasing;

/// <summary>
/// One delivery of goods against an order, together with the supplier invoice reference.
/// Its total is what the business owes the supplier for the delivery. It is never edited afterwards.
/// </summary>
public sealed class GoodsReceipt : Entity
{
    public const int InvoiceNumberMaxLength = 50;

    private readonly List<GoodsReceiptItem> _items = [];

    private GoodsReceipt()
    {
    }

    public string Number { get; private set; } = string.Empty;

    public int PurchaseOrderId { get; private set; }

    public int SupplierId { get; private set; }

    public int WarehouseId { get; private set; }

    public string? SupplierInvoiceNumber { get; private set; }

    public decimal Total { get; private set; }

    public Guid? ReceivedByUserId { get; private set; }

    public DateTime ReceivedAtUtc { get; private set; } = DateTime.UtcNow;

    public IReadOnlyList<GoodsReceiptItem> Items => _items;

    internal static GoodsReceipt Create(PurchaseOrder order, IEnumerable<GoodsReceiptLine> lines, string? supplierInvoiceNumber, Guid? userId)
    {
        var receipt = new GoodsReceipt
        {
            Number = $"GR-{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            PurchaseOrder = order,
            SupplierId = order.SupplierId,
            WarehouseId = order.WarehouseId,
            SupplierInvoiceNumber = Text.Optional(supplierInvoiceNumber, InvoiceNumberMaxLength, PurchasingErrors.InvoiceNumberTooLong),
            ReceivedByUserId = userId,
        };

        receipt._items.AddRange(lines.Select(GoodsReceiptItem.From));
        receipt.Total = receipt._items.Sum(i => i.LineTotal);
        return receipt;
    }

    /// <summary>Navigation used only so one save writes the order and its receipt together.</summary>
    public PurchaseOrder? PurchaseOrder { get; private set; }
}
