namespace POS.Application.Modules.Inventory.Counts;

public sealed record StockCountDetailDto(StockCountDto Count, IReadOnlyList<StockCountLineDto> Lines);
