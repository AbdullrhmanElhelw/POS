namespace POS.Application.Modules.Dashboard;

public sealed record RecentSaleDto(int Id, string Number, string Cashier, decimal Total, decimal Returned, DateTime CreatedAtUtc);
