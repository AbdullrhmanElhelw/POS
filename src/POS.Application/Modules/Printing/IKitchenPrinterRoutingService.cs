using POS.Application.Modules.Sales;
using POS.Domain.Settings;

namespace POS.Application.Modules.Printing;

public sealed record KitchenPrinterDto(int Id, string Name, PrinterMode Mode, string Target, int PaperMm, bool IsActive);

public sealed record CategoryPrinterRouteDto(int CategoryId, string CategoryName, int KitchenPrinterId, string PrinterName);

public sealed record CategoryPrinterRouteInput(int CategoryId, int KitchenPrinterId);

/// <summary>Manages named kitchen/bar printers, kitchens, routing levels, and resolves prep ticket targets.</summary>
public interface IKitchenPrinterRoutingService
{
    Task<IReadOnlyList<KitchenPrinterDto>> GetPrintersAsync(CancellationToken ct = default);
    Task SavePrinterAsync(int? id, string name, PrinterMode mode, string target, int paperMm, bool isActive, CancellationToken ct = default);
    Task DeletePrinterAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<KitchenDto>> GetKitchensAsync(CancellationToken ct = default);
    Task SaveKitchenAsync(int? id, string name, int? kitchenPrinterId, bool isActive, IReadOnlyCollection<int> categoryIds, CancellationToken ct = default);
    Task DeleteKitchenAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<CategoryPrinterRouteDto>> GetCategoryRoutesAsync(CancellationToken ct = default);
    Task SaveCategoryRoutesAsync(IReadOnlyList<CategoryPrinterRouteInput> routes, CancellationToken ct = default);

    Task<IReadOnlyList<ProductPrinterRouteDto>> GetProductRoutesAsync(CancellationToken ct = default);
    Task SaveProductRoutesAsync(IReadOnlyList<ProductPrinterRouteInput> routes, CancellationToken ct = default);

    Task UpdateRoutingSettingsAsync(KitchenRoutingLevel level, bool printBackupReceipt, CancellationToken ct = default);

    Task<IReadOnlyDictionary<int, ResolvedKitchenTarget?>> ResolveProductTargetsAsync(
        IEnumerable<int> productIds,
        KitchenRoutingLevel level,
        PrinterConfig? fallbackConfig,
        CancellationToken ct = default);

    Task<IReadOnlyList<KitchenTicketPreviewDto>> PreviewSaleTicketsAsync(
        SaleDto sale,
        bool arabic,
        CancellationToken ct = default);

    Task<IReadOnlyList<KitchenTicketPreviewDto>> PreviewSampleTicketsAsync(
        KitchenRoutingLevel level,
        bool printBackupReceipt,
        bool arabic,
        CancellationToken ct = default);
}
