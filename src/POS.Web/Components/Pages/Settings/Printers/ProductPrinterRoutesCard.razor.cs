using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Printing;

namespace POS.Web.Components.Pages.Settings.Printers;

public sealed class ProductRouteRowModel
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public int? KitchenPrinterId { get; set; }
}

public partial class ProductPrinterRoutesCard
{
    private string _query = string.Empty;

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IList<ProductRouteRowModel> Products { get; set; } = [];
    [Parameter, EditorRequired] public IReadOnlyList<KitchenPrinterDto> Printers { get; set; } = [];
    [Parameter] public bool Saving { get; set; }
    [Parameter] public EventCallback OnSave { get; set; }

    private IReadOnlyList<ProductRouteRowModel> Filtered =>
        string.IsNullOrWhiteSpace(_query)
            ? Products.ToList()
            : Products.Where(p => p.ProductName.Contains(_query.Trim(), StringComparison.OrdinalIgnoreCase)
                || p.CategoryName.Contains(_query.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

    private static void OnChanged(ProductRouteRowModel row, ChangeEventArgs e)
    {
        row.KitchenPrinterId = int.TryParse(e.Value?.ToString(), out var id) && id > 0 ? id : null;
    }
}
