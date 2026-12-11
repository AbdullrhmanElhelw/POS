namespace POS.Application.Modules.Dashboard;

public sealed record TopProductDto(string Name, string Sku, decimal Quantity, decimal Revenue);
