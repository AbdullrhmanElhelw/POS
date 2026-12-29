using POS.Domain.Common;

namespace POS.Domain.Settings;

/// <summary>Routes all kitchen items belonging to a product category to a specific <see cref="KitchenPrinter"/>.</summary>
public sealed class CategoryPrinterRoute : Entity
{
    private CategoryPrinterRoute()
    {
    }

    public int CategoryId { get; private set; }

    public int KitchenPrinterId { get; private set; }

    public static CategoryPrinterRoute Create(int categoryId, int kitchenPrinterId) =>
        new() { CategoryId = categoryId, KitchenPrinterId = kitchenPrinterId };

    public void SetPrinter(int kitchenPrinterId)
    {
        KitchenPrinterId = kitchenPrinterId;
        MarkUpdated();
    }
}
