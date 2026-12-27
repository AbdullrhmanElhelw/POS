using POS.Domain.Common;

namespace POS.Domain.Sales;

public enum TableOrderStatus
{
    Open = 1,
    Closed = 2,
    Cancelled = 3,
}

public sealed class TableOrder : Entity
{
    private readonly List<TableOrderItem> _items = [];

    private TableOrder()
    {
    }

    public int TableId { get; private set; }
    public string TableName { get; private set; } = string.Empty;
    public int ShiftId { get; private set; }
    public Guid CashierUserId { get; private set; }
    public string CashierName { get; private set; } = string.Empty;
    public int? CustomerId { get; private set; }
    public int WarehouseId { get; private set; }
    public TableOrderStatus Status { get; private set; } = TableOrderStatus.Open;
    public int KitchenTicketNumber { get; private set; }
    public DateTime? KitchenPrintedAtUtc { get; private set; }
    public int? ClosedSaleId { get; private set; }
    public DateTime? ClosedAtUtc { get; private set; }
    public IReadOnlyList<TableOrderItem> Items => _items;

    public static TableOrder Open(
        int tableId,
        string tableName,
        int shiftId,
        Guid cashierUserId,
        string cashierName,
        int warehouseId,
        int? customerId,
        int kitchenTicketNumber)
    {
        return new TableOrder
        {
            TableId = tableId,
            TableName = tableName,
            ShiftId = shiftId,
            CashierUserId = cashierUserId,
            CashierName = cashierName,
            WarehouseId = warehouseId,
            CustomerId = customerId,
            KitchenTicketNumber = kitchenTicketNumber,
            Status = TableOrderStatus.Open,
        };
    }

    public void ReplaceItems(IEnumerable<TableOrderItem> items, int? customerId, int warehouseId)
    {
        _items.Clear();
        _items.AddRange(items);
        CustomerId = customerId;
        WarehouseId = warehouseId;
        MarkUpdated();
    }

    public void MarkKitchenPrinted()
    {
        KitchenPrintedAtUtc = DateTime.UtcNow;
        MarkUpdated();
    }

    public void Close(int saleId)
    {
        Status = TableOrderStatus.Closed;
        ClosedSaleId = saleId;
        ClosedAtUtc = DateTime.UtcNow;
        MarkUpdated();
    }

    public void Cancel()
    {
        Status = TableOrderStatus.Cancelled;
        ClosedAtUtc = DateTime.UtcNow;
        MarkUpdated();
    }
}

public sealed class TableOrderItem : Entity
{
    private TableOrderItem()
    {
    }

    public int TableOrderId { get; private set; }
    public int ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public string Sku { get; private set; } = string.Empty;
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal LineDiscount { get; private set; }
    public decimal? TaxRatePercent { get; private set; }
    public bool DiscountAllowed { get; private set; }
    public string? Note { get; private set; }
    public decimal PrintedQuantity { get; private set; }
    public decimal LastDeltaQuantity { get; private set; }

    public static TableOrderItem Create(
        int productId,
        string productName,
        string sku,
        decimal quantity,
        decimal unitPrice,
        decimal lineDiscount,
        decimal? taxRatePercent,
        bool discountAllowed,
        string? note = null,
        decimal printedQuantity = 0m,
        decimal lastDeltaQuantity = 0m) => new()
        {
            ProductId = productId,
            ProductName = productName,
            Sku = sku,
            Quantity = quantity,
            UnitPrice = unitPrice,
            LineDiscount = lineDiscount,
            TaxRatePercent = taxRatePercent,
            DiscountAllowed = discountAllowed,
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
            PrintedQuantity = printedQuantity,
            LastDeltaQuantity = lastDeltaQuantity,
        };
}
