using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups.Management;
using POS.Application.Modules.Catalog.Products;

namespace POS.Web.Components.Pages.Sales.PosComponents;

public partial class PosProductGrid
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public IReadOnlyList<string> Errors { get; set; } = [];
    [Parameter] public EventCallback OnDismissErrors { get; set; }

    [Parameter] public IReadOnlyList<LookupRow> Categories { get; set; } = [];
    [Parameter] public int? CategoryId { get; set; }
    [Parameter] public EventCallback<int?> OnSelectCategory { get; set; }

    [Parameter] public IReadOnlyList<ProductDto> Products { get; set; } = [];
    [Parameter] public IReadOnlyDictionary<int, decimal> Stock { get; set; } = new Dictionary<int, decimal>();
    [Parameter] public bool AllowNegativeStock { get; set; }
    [Parameter] public POS.Domain.Catalog.PriceTier PriceTier { get; set; } = POS.Domain.Catalog.PriceTier.Tier1;
    [Parameter, EditorRequired] public Func<decimal, string> FormatMoney { get; set; } = default!;
    [Parameter] public EventCallback<ProductDto> OnAddProduct { get; set; }

    private string ChipClass(int? id) => id == CategoryId ? "pos-chip pos-chip-on" : "pos-chip";

    private static string StockBadge(decimal stock) => stock <= 0 ? "pos-stock pos-stock-out" : stock <= 5 ? "pos-stock pos-stock-low" : "pos-stock pos-stock-ok";

    private string StockText(decimal stock) => stock <= 0 ? L["Pos.Stock.Out"] : stock <= 5 ? $"{L["Pos.Stock.Low"]} {stock:0.##}" : $"{L["Pos.Stock.In"]} {stock:0.##}";
}
