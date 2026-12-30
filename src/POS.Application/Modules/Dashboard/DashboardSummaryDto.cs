namespace POS.Application.Modules.Dashboard;

/// <summary>Everything the dashboard shows, computed from stored transactions.</summary>
public sealed record DashboardSummaryDto(
    int ActiveProducts,
    int ActiveWarehouses,
    int LowStockItems,
    int MovementsToday,
    int SalesToday,
    decimal GrossSalesToday,
    decimal ReturnsToday,
    decimal NetSalesToday,
    decimal GrossProfitToday,
    decimal ExpensesToday,
    decimal InventoryValue,
    IReadOnlyList<DailySalesPointDto> SalesTrend,
    IReadOnlyList<PaymentSliceDto> PaymentMethods,
    IReadOnlyList<TopProductDto> TopProducts,
    IReadOnlyList<LowStockItemDto> LowStock,
    IReadOnlyList<OpenShiftDto> OpenShifts,
    IReadOnlyList<RecentSaleDto> RecentSales,
    int PendingExpensesCount = 0);
