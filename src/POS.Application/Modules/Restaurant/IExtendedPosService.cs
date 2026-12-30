using POS.Domain.Delivery;
using POS.Domain.Sales;

namespace POS.Application.Modules.Restaurant;

public sealed record DeliveryZoneDto(int Id, string Name, decimal Fee, bool IsActive);
public sealed record DeliveryDriverDto(int Id, string Name, string? Phone, bool IsActive, int ActiveOrderCount = 0);
public sealed record TableSectionDto(int Id, string Name, int DisplayOrder, bool IsActive, int TableCount = 0, int OccupiedCount = 0);
public sealed record RestaurantTableDto(int Id, string Name, string Code, int Capacity, bool IsActive, int? OpenOrderId = null, int OpenItemCount = 0, decimal OpenTotal = 0m, int? SectionId = null, string? SectionName = null);

public sealed record TableOrderItemInput(
    int ProductId, string ProductName, string Sku, decimal Quantity, decimal UnitPrice, decimal LineDiscount, decimal? TaxRatePercent, bool DiscountAllowed,
    string? Note = null, decimal PrintedQuantity = 0m, decimal LastDeltaQuantity = 0m);

public sealed record TableOrderDto(
    int Id, int TableId, string TableName, int ShiftId, string CashierName, int? CustomerId, int WarehouseId,
    int KitchenTicketNumber, DateTime CreatedAtUtc, DateTime? KitchenPrintedAtUtc,
    IReadOnlyList<TableOrderItemInput> Items, string? SectionName = null);

public sealed record DispatchOrderDto(
    int SaleId, int ReceiptSequence, string Number, DateTime CreatedAtUtc, string? CustomerName, string? CustomerPhone,
    string? DeliveryAddress, string? DeliveryZoneName, decimal DeliveryFee, decimal Total, decimal CashAmount,
    int? DriverId, string? DriverName, DateTime? DispatchedAtUtc, DateTime? DeliveredAtUtc = null);

public sealed record DispatchManifestDto(
    string DriverName, string? DriverPhone, DateTime DispatchedAtUtc,
    IReadOnlyList<DispatchOrderDto> Orders, decimal TotalOrdersAmount, decimal TotalDeliveryFees, decimal TotalCashToCollect);

public sealed record ShiftReportDto(
    int ShiftId, string RegisterName, string CashierName, DateTime OpenedAtUtc, DateTime? ClosedAtUtc,
    decimal OpeningAmount, decimal ExpectedCash, decimal? CountedCash, decimal? Variance,
    int InvoiceCount, decimal GrossSales, decimal ReturnsTotal, decimal NetSales,
    decimal CashSales, decimal CardSales, decimal CreditSales, decimal DeliveryFees,
    decimal CashInTotal, decimal CashOutTotal,
    decimal DiscountsTotal = 0m,
    int VoidedCount = 0,
    decimal VoidedTotal = 0m,
    decimal ExpensesTotal = 0m,
    decimal NetProfit = 0m,
    IReadOnlyList<EndOfDayOrderRowDto>? Orders = null);

public sealed record CashierUserOptionDto(Guid Id, string UserName, string FullName);

public sealed record EndOfDayOrderRowDto(
    int SaleId,
    int ReceiptSequence,
    string Number,
    string? CustomerName,
    decimal NetTotal,
    decimal DiscountTotal = 0m,
    bool IsVoided = false,
    string? VoidReason = null,
    decimal VoidedTotal = 0m);

public sealed record FilteredSalesReportDto(
    int InvoiceCount, decimal GrossSales, decimal Returns, decimal NetSales,
    decimal CashTotal, decimal CardTotal, decimal CreditTotal, decimal DeliveryFeesTotal,
    IReadOnlyList<CashierSalesBreakdownDto> ByCashier,
    IReadOnlyList<OrderTypeBreakdownDto> ByOrderType,
    IReadOnlyList<EndOfDayOrderRowDto>? Orders = null,
    decimal DiscountsTotal = 0m,
    int VoidedCount = 0,
    decimal VoidedTotal = 0m,
    decimal ExpensesTotal = 0m,
    decimal CashInTotal = 0m,
    decimal CashOutTotal = 0m,
    decimal NetProfit = 0m);

public sealed record VoidedSaleRowDto(
    int SaleId, int ReceiptSequence, string Number, DateTime CreatedAtUtc, DateTime VoidedAtUtc,
    string CashierName, string? VoidedBy, string? CustomerName, string? Reason, decimal Total);

public sealed record SalesReturnRowDto(
    int ReturnId, int SaleId, int ReceiptSequence, string SaleNumber, DateTime CreatedAtUtc,
    string CashierName, string? CustomerName, RefundMethod Method, string? Reason, decimal Total);

public sealed record VoidsReturnsReportDto(
    IReadOnlyList<VoidedSaleRowDto> Voids,
    IReadOnlyList<SalesReturnRowDto> Returns,
    decimal TotalVoided,
    decimal TotalReturned,
    IReadOnlyList<PartialVoidReportRowDto>? PartialVoids = null);

public sealed record CashierSalesBreakdownDto(string CashierName, int InvoiceCount, decimal NetSales);
public sealed record OrderTypeBreakdownDto(OrderType OrderType, int InvoiceCount, decimal NetSales);

public sealed record PurchasesReportDto(int OrderCount, decimal TotalPurchased, decimal ReturnCount, decimal TotalReturned);
public sealed record CustomerReportRowDto(int Id, string Name, string? Phone, int InvoiceCount, decimal TotalSpent, decimal CreditAmount);
public sealed record ShiftReportRowDto(int Id, string RegisterName, string CashierName, DateTime OpenedAtUtc, DateTime? ClosedAtUtc, decimal OpeningAmount, decimal ExpectedCash, decimal? CountedCash, decimal? Variance);
public sealed record DeliveryZoneReportRowDto(string ZoneName, int OrderCount, decimal DeliveryFees, decimal SalesTotal);

public interface IExtendedPosService
{
    Task<IReadOnlyList<DeliveryZoneDto>> GetZonesAsync(bool activeOnly = false, CancellationToken ct = default);
    Task SaveZoneAsync(int? id, string name, decimal fee, bool isActive, CancellationToken ct = default);
    Task<bool> DeleteZoneAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<DeliveryDriverDto>> GetDriversAsync(bool activeOnly = false, CancellationToken ct = default);
    Task SaveDriverAsync(int? id, string name, string? phone, bool isActive, CancellationToken ct = default);
    Task<bool> DeleteDriverAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<TableSectionDto>> GetSectionsAsync(bool activeOnly = false, CancellationToken ct = default);
    Task SaveSectionAsync(int? id, string name, int displayOrder, bool isActive, CancellationToken ct = default);

    Task<IReadOnlyList<RestaurantTableDto>> GetTablesAsync(bool activeOnly = false, CancellationToken ct = default);
    Task SaveTableAsync(int? id, string name, string code, int capacity, bool isActive, int? sectionId = null, CancellationToken ct = default);
    Task CreateBulkTablesAsync(int sectionId, int count, string prefix, int capacity, CancellationToken ct = default);

    Task<TableOrderDto?> GetOpenTableOrderAsync(int tableId, CancellationToken ct = default);
    Task<TableOrderDto?> GetTableOrderByIdAsync(int orderId, CancellationToken ct = default);
    Task<int> SaveAndPrintKitchenOrderAsync(int tableId, int shiftId, Guid cashierUserId, string cashierName, int warehouseId, int? customerId, IReadOnlyList<TableOrderItemInput> items, CancellationToken ct = default);
    Task CloseTableOrderAsync(int tableOrderId, int saleId, CancellationToken ct = default);

    Task<IReadOnlyList<DispatchOrderDto>> GetDeliveryOrdersAsync(DateOnly? date, bool pendingOnly, CancellationToken ct = default);
    Task<DispatchManifestDto> AssignDriverAsync(int driverId, IReadOnlyCollection<int> saleIds, CancellationToken ct = default);
    Task CompleteDeliveryAsync(int saleId, CancellationToken ct = default);
    Task CompleteDriverDeliveriesAsync(int driverId, CancellationToken ct = default);

    Task<ShiftReportDto?> GetShiftReportAsync(int shiftId, CancellationToken ct = default);
    Task<IReadOnlyList<CashierUserOptionDto>> GetCashierUsersAsync(CancellationToken ct = default);
    Task<FilteredSalesReportDto> GetFilteredSalesReportAsync(DateOnly from, DateOnly to, Guid? userId, CancellationToken ct = default);
    Task<PurchasesReportDto> GetPurchasesReportAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<IReadOnlyList<CustomerReportRowDto>> GetCustomersReportAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<IReadOnlyList<ShiftReportRowDto>> GetShiftsReportAsync(DateOnly from, DateOnly to, Guid? userId, CancellationToken ct = default);
    Task<IReadOnlyList<DeliveryZoneReportRowDto>> GetDeliveryZonesReportAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<VoidsReturnsReportDto> GetVoidsAndReturnsReportAsync(DateOnly from, DateOnly to, Guid? userId, CancellationToken ct = default);
}
