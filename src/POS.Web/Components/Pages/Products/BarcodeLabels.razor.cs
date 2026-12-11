using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Products;
using POS.Application.Modules.Catalog.Products.Queries.SearchProducts;

namespace POS.Web.Components.Pages.Products;

public partial class BarcodeLabels
{
    private readonly Dictionary<int, (ProductDto Product, int Copies)> _selected = [];
    private IReadOnlyList<ProductDto>? _results;
    private string? _term;
    private string _size = "label-md";
    private bool _showPrice = true;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override Task InitializeAsync() => SearchAsync();

    private async Task SearchAsync()
    {
        var result = await Sender.Send(new SearchProductsQuery { Term = _term, PageSize = 50 });
        _results = result.Value?.Items ?? [];
    }

    private void SetCopies(ProductDto product, string? text)
    {
        var copies = int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? Math.Clamp(value, 0, 500) : 0;
        if (copies == 0)
        {
            _selected.Remove(product.Id);
        }
        else
        {
            _selected[product.Id] = (product, copies);
        }
    }
}
