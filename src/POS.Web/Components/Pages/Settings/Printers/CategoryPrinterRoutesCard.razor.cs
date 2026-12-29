using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups;
using POS.Application.Modules.Printing;

namespace POS.Web.Components.Pages.Settings.Printers;

public sealed class CategoryRouteRowModel
{
    public Guid Key { get; } = Guid.NewGuid();
    public int CategoryId { get; set; }
    public int KitchenPrinterId { get; set; }
}

public partial class CategoryPrinterRoutesCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IList<CategoryRouteRowModel> Routes { get; set; } = [];
    [Parameter, EditorRequired] public IReadOnlyList<LookupItem> Categories { get; set; } = [];
    [Parameter, EditorRequired] public IReadOnlyList<KitchenPrinterDto> Printers { get; set; } = [];
    [Parameter] public bool Saving { get; set; }
    [Parameter] public EventCallback OnSave { get; set; }

    private void AddRow() => Routes.Add(new CategoryRouteRowModel
    {
        KitchenPrinterId = Printers.FirstOrDefault()?.Id ?? 0,
    });

    private void RemoveRow(int index)
    {
        if (index >= 0 && index < Routes.Count)
        {
            Routes.RemoveAt(index);
        }
    }

    private static void SetCategory(CategoryRouteRowModel row, ChangeEventArgs e)
    {
        if (int.TryParse(e.Value?.ToString(), out var id)) row.CategoryId = id;
    }

    private static void SetPrinter(CategoryRouteRowModel row, ChangeEventArgs e)
    {
        if (int.TryParse(e.Value?.ToString(), out var id)) row.KitchenPrinterId = id;
    }
}
