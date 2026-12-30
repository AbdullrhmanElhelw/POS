using POS.Domain.Sales;

namespace POS.Application.Modules.Sales;

public sealed record SaleItemDto(
    int ProductId, string ProductName, string Sku, string UnitSymbol, decimal Quantity, decimal UnitPrice, decimal Discount, decimal LineTotal,
    decimal ReturnedQuantity, string? Note = null, decimal VoidedQuantity = 0m)
{
    public decimal RemainingQuantity => Quantity - ReturnedQuantity - VoidedQuantity;
}

public sealed record SalePaymentDto(PaymentMethod Method, decimal Amount);

public sealed record SalesReturnItemDto(string ProductName, decimal Quantity, decimal Amount, bool Restock);

public sealed record SalesReturnDto(
    int Id, string Number, DateTime CreatedAtUtc, string UserName, string? Reason, RefundMethod Method, decimal Total,
    decimal CashRefunded, decimal AccountCredited, IReadOnlyList<SalesReturnItemDto> Items);

public sealed record SaleDto(
    int Id,
    string Number,
    DateTime CreatedAtUtc,
    int ShiftId,
    string CashierName,
    int? CustomerId,
    string? CustomerName,
    string WarehouseName,
    decimal Subtotal,
    decimal LineDiscounts,
    decimal InvoiceDiscount,
    decimal TaxRate,
    decimal TaxAmount,
    decimal Total,
    decimal ChangeGiven,
    SaleStatus Status,
    decimal ReturnedTotal,
    IReadOnlyList<SaleItemDto> Items,
    IReadOnlyList<SalePaymentDto> Payments,
    IReadOnlyList<SalesReturnDto> Returns,
    int ReceiptSequence = 0,
    OrderType OrderType = OrderType.Takeaway,
    string? TableName = null,
    string? DeliveryZoneName = null,
    decimal DeliveryFee = 0m,
    string? DeliveryAddress = null,
    string? DriverName = null,
    DateTime? DispatchedAtUtc = null,
    decimal VoidedItemsTotal = 0m,
    IReadOnlyList<SaleVoidItemDto>? VoidItems = null,
    decimal ServiceChargeRate = 0m,
    decimal ServiceChargeAmount = 0m);
