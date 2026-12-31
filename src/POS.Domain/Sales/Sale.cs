using POS.Domain.Common;

namespace POS.Domain.Sales;

/// <summary>
/// A completed sale. Every rule about prices, discounts, totals and how it was paid lives here,
/// so the POS screen only collects input and displays the result.
/// </summary>
public sealed class Sale : Entity
{
    public const int NumberMaxLength = 30;
    public const int NameMaxLength = 100;

    private readonly List<SaleItem> _items = [];
    private readonly List<SalePayment> _payments = [];
    private readonly List<SalesReturn> _returns = [];
    private readonly List<SaleVoidItem> _voidItems = [];

    private Sale()
    {
    }

    public string Number { get; private set; } = string.Empty;

    /// <summary>Sequential customer-facing invoice number starting at 1.</summary>
    public int ReceiptSequence { get; private set; }

    public OrderType OrderType { get; private set; } = OrderType.Takeaway;

    public int? TableId { get; private set; }

    public string? TableName { get; private set; }

    public int? DeliveryZoneId { get; private set; }

    public string? DeliveryZoneName { get; private set; }

    public decimal DeliveryFee { get; private set; }

    public string? DeliveryAddress { get; private set; }

    public int? DriverId { get; private set; }

    public string? DriverName { get; private set; }

    public DateTime? DispatchedAtUtc { get; private set; }

    public DateTime? DeliveredAtUtc { get; private set; }

    public int ShiftId { get; private set; }

    public Guid CashierUserId { get; private set; }

    public string CashierName { get; private set; } = string.Empty;

    public int? CustomerId { get; private set; }

    public int WarehouseId { get; private set; }

    public decimal InvoiceDiscount { get; private set; }

    public decimal TaxRate { get; private set; }

    public decimal TaxAmount { get; private set; }

    public decimal ServiceChargeRate { get; private set; }

    public decimal ServiceChargeAmount { get; private set; }

    public decimal Total { get; private set; }

    /// <summary>Cash handed back to the customer.</summary>
    public decimal ChangeGiven { get; private set; }

    public IReadOnlyList<SaleItem> Items => _items;

    public IReadOnlyList<SalePayment> Payments => _payments;

    public IReadOnlyList<SalesReturn> Returns => _returns;

    public IReadOnlyList<SaleVoidItem> VoidItems => _voidItems;

    public decimal ReturnedTotal => _returns.Sum(r => r.Total);

    public decimal VoidedItemsTotal => _voidItems.Sum(v => v.Amount);

    /// <summary>When the invoice was cancelled, or null for a live invoice.</summary>
    public DateTime? VoidedAtUtc { get; private set; }

    public string? VoidReason { get; private set; }

    public string? VoidedBy { get; private set; }

    public bool IsVoided => VoidedAtUtc is not null;

    public SaleStatus Status => IsVoided
        ? SaleStatus.Cancelled
        : ReturnedTotal <= 0
            ? SaleStatus.Completed
            : ReturnedTotal >= Total ? SaleStatus.Returned : SaleStatus.PartiallyReturned;

    public decimal CashAmount => AmountOf(PaymentMethod.Cash);

    public decimal CreditAmount => AmountOf(PaymentMethod.Credit);

    public decimal PaidAmount => Total - CreditAmount;

    /// <summary>Client-generated key of the submit action. A repeated submit with the same key returns the first sale instead of making a second one.</summary>
    public Guid? SubmissionId { get; private set; }

    public void TagSubmission(Guid submissionId) => SubmissionId = submissionId;

    public void SetReceiptSequence(int sequence) => ReceiptSequence = sequence;

    public void SetOrderContext(
        OrderType orderType,
        int? tableId,
        string? tableName,
        int? deliveryZoneId,
        string? deliveryZoneName,
        string? deliveryAddress)
    {
        OrderType = orderType;
        TableId = tableId;
        TableName = Text.Optional(tableName, 60, SalesErrors.PaymentInvalid);
        DeliveryZoneId = deliveryZoneId;
        DeliveryZoneName = Text.Optional(deliveryZoneName, 100, SalesErrors.PaymentInvalid);
        DeliveryAddress = Text.Optional(deliveryAddress, 250, SalesErrors.PaymentInvalid);
        MarkUpdated();
    }

    public void AssignDriver(int driverId, string driverName)
    {
        DriverId = driverId;
        DriverName = Text.Required(driverName, NameMaxLength, SalesErrors.PaymentInvalid, SalesErrors.PaymentInvalid);
        DispatchedAtUtc = DateTime.UtcNow;
        DeliveredAtUtc = null;
        MarkUpdated();
    }

    public void CompleteDelivery()
    {
        DeliveredAtUtc = DateTime.UtcNow;
        MarkUpdated();
    }

    public static Sale Create(
        int shiftId,
        Guid cashierUserId,
        string? cashierName,
        int? customerId,
        int warehouseId,
        IReadOnlyList<SaleLineInput> lines,
        decimal invoiceDiscount,
        decimal taxRatePercent,
        SaleTender tender,
        string invoicePrefix = "INV",
        decimal maxDiscountPercent = 100m,
        decimal deliveryFee = 0m,
        decimal serviceChargePercent = 0m,
        bool taxEnabled = true,
        bool pricesIncludeTax = false,
        bool calcTaxAfterDiscount = true,
        bool calcServiceAfterDiscount = true)
    {
        if (lines.Count == 0)
        {
            throw new DomainException(SalesErrors.LinesRequired);
        }

        if (lines.Select(l => l.ProductId).Distinct().Count() != lines.Count)
        {
            throw new DomainException(SalesErrors.DuplicateProduct);
        }

        if (serviceChargePercent < 0 || serviceChargePercent > 100m)
        {
            throw new DomainException("Settings.ServiceCharge.Invalid");
        }

        var sale = new Sale
        {
            Number = $"{invoicePrefix}-{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            ShiftId = shiftId,
            CashierUserId = cashierUserId,
            CashierName = Text.Optional(cashierName, NameMaxLength, SalesErrors.PaymentInvalid) ?? string.Empty,
            CustomerId = customerId,
            WarehouseId = warehouseId,
            TaxRate = taxEnabled ? taxRatePercent : 0m,
            ServiceChargeRate = serviceChargePercent,
        };

        sale._items.AddRange(lines.Select(SaleItem.Create));

        var totals = SaleTotals.Calculate(
            lines.Select(l => new PricedLine(l.Quantity, l.UnitPrice, l.Discount, l.TaxRatePercent)),
            invoiceDiscount,
            taxRatePercent,
            serviceChargePercent,
            taxEnabled,
            pricesIncludeTax,
            calcTaxAfterDiscount,
            calcServiceAfterDiscount);
        if (invoiceDiscount < 0 || invoiceDiscount > totals.Subtotal - totals.LineDiscounts)
        {
            throw new DomainException(SalesErrors.InvoiceDiscountInvalid);
        }

        if (totals.LineDiscounts + invoiceDiscount > totals.Subtotal * maxDiscountPercent / 100m)
        {
            throw new DomainException(SalesErrors.DiscountLimitExceeded);
        }

        if (totals.Total <= 0)
        {
            throw new DomainException(SalesErrors.TotalInvalid);
        }

        if (deliveryFee < 0)
        {
            throw new DomainException("Delivery.FeeInvalid");
        }

        sale.InvoiceDiscount = invoiceDiscount;
        sale.TaxAmount = totals.Tax;
        sale.ServiceChargeAmount = totals.ServiceCharge;
        sale.DeliveryFee = deliveryFee;
        sale.Total = totals.Total + deliveryFee;
        sale.ApplyTender(tender);
        return sale;
    }

    /// <summary>
    /// Takes goods back. The refund for each line is its share of what the customer really paid
    /// (after the invoice discount and tax). Unpaid credit is reduced first; the rest goes out by <paramref name="method"/>.
    /// </summary>
    public SalesReturn Return(
        IReadOnlyList<ReturnLineInput> lines, RefundMethod method, string? reason, int shiftId, Guid userId, string? userName)
    {
        if (IsVoided)
        {
            throw new DomainException(SalesErrors.SaleVoided);
        }

        var requested = lines.Where(l => l.Quantity > 0).ToList();
        if (requested.Count == 0)
        {
            throw new DomainException(SalesErrors.ReturnNothing);
        }

        var itemsTotal = _items.Sum(i => i.LineTotal);
        var factor = itemsTotal == 0 ? 0 : Total / itemsTotal;
        var returnItems = new List<SalesReturnItem>();
        foreach (var line in requested)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == line.ProductId)
                ?? throw new DomainException(SalesErrors.ReturnLineNotFound);
            var amount = item.TakeBack(line.Quantity, decimal.Round(item.LineTotal * factor, 2, MidpointRounding.AwayFromZero));
            returnItems.Add(SalesReturnItem.Create(item, line.Quantity, amount, line.Restock));
        }

        var total = returnItems.Sum(i => i.Amount);
        var openDebt = CreditAmount - _returns.Sum(r => r.DebtReduced);
        var debtReduced = Math.Min(total, Math.Max(0, openDebt));
        if ((method == RefundMethod.Account || debtReduced > 0) && CustomerId is null)
        {
            throw new DomainException(SalesErrors.ReturnNeedsCustomer);
        }

        var saleReturn = SalesReturn.Create(shiftId, userId, userName, reason, method, debtReduced, returnItems);
        _returns.Add(saleReturn);
        return saleReturn;
    }

    /// <summary>
    /// Cancels the whole invoice. Only an invoice with no returns can be cancelled, and only once.
    /// The caller puts the goods back and reverses the money.
    /// </summary>
    public void Void(string? reason, string? userName, bool requireReason = true)
    {
        if (IsVoided)
        {
            throw new DomainException(SalesErrors.VoidAlreadyDone);
        }

        if (_returns.Count > 0)
        {
            throw new DomainException(SalesErrors.VoidHasReturns);
        }

        VoidReason = requireReason
            ? Text.Required(reason, 300, SalesErrors.VoidReasonRequired, SalesErrors.VoidReasonTooLong)
            : Text.Optional(reason, 300, SalesErrors.VoidReasonTooLong);
        VoidedBy = Text.Optional(userName, NameMaxLength, SalesErrors.PaymentInvalid);
        VoidedAtUtc = DateTime.UtcNow;
        MarkUpdated();
    }

    /// <summary>Voids specific item quantities on an active invoice without cancelling the entire sale.</summary>
    public IReadOnlyList<SaleVoidItem> VoidPartial(IReadOnlyList<VoidLineInput> lines, string? reason, string? userName)
    {
        if (IsVoided)
        {
            throw new DomainException(SalesErrors.VoidAlreadyDone);
        }

        var validReason = Text.Required(reason, SaleVoidItem.ReasonMaxLength, SalesErrors.VoidReasonRequired, SalesErrors.VoidReasonTooLong);
        var active = lines.Where(l => l.Quantity > 0).ToList();
        if (active.Count == 0)
        {
            throw new DomainException(SalesErrors.ReturnNothing);
        }

        var preInvoiceDiscountTotal = _items.Sum(i => i.LineTotal);
        var created = new List<SaleVoidItem>(active.Count);
        foreach (var line in active)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == line.ProductId)
                ?? throw new DomainException(SalesErrors.ReturnLineNotFound);
            var netLine = preInvoiceDiscountTotal <= 0
                ? item.LineTotal
                : decimal.Round(item.LineTotal - InvoiceDiscount * item.LineTotal / preInvoiceDiscountTotal, 2, MidpointRounding.AwayFromZero);
            var amount = item.VoidQuantity(line.Quantity, netLine);
            var entry = SaleVoidItem.Create(item.ProductId, item.ProductName, line.Quantity, amount, validReason, userName);
            _voidItems.Add(entry);
            created.Add(entry);
        }

        MarkUpdated();
        return created;
    }

    private void ApplyTender(SaleTender tender)
    {
        if (tender.CashTendered < 0 || tender.CardAmount < 0 || tender.CreditAmount < 0)
        {
            throw new DomainException(SalesErrors.PaymentInvalid);
        }

        if (tender.CreditAmount > 0 && CustomerId is null)
        {
            throw new DomainException(SalesErrors.CreditNeedsCustomer);
        }

        var cashDue = Total - tender.CardAmount - tender.CreditAmount;
        if (cashDue < 0)
        {
            throw new DomainException(SalesErrors.PaymentExceedsTotal);
        }

        if (tender.CashTendered < cashDue)
        {
            throw new DomainException(SalesErrors.PaymentShort);
        }

        ChangeGiven = tender.CashTendered - cashDue;
        AddPayment(PaymentMethod.Cash, cashDue);
        AddPayment(PaymentMethod.Card, tender.CardAmount);
        AddPayment(PaymentMethod.Credit, tender.CreditAmount);
    }

    private void AddPayment(PaymentMethod method, decimal amount)
    {
        if (amount > 0)
        {
            _payments.Add(SalePayment.Create(method, amount));
        }
    }

    private decimal AmountOf(PaymentMethod method) => _payments.Where(p => p.Method == method).Sum(p => p.Amount);
}
