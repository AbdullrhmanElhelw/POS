using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Products;

namespace POS.Web.Components.Shared;

/// <summary>A search box plus a list of matching products. The parent runs the search, so it keeps the user's permissions.</summary>
public partial class ProductPicker
{
    private string _term = string.Empty;

    [Parameter, EditorRequired]
    public string Id { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public IReadOnlyList<ProductDto> Options { get; set; } = [];

    [Parameter]
    public int Value { get; set; }

    [Parameter]
    public EventCallback<int> ValueChanged { get; set; }

    [Parameter, EditorRequired]
    public EventCallback<string> OnSearch { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private Task SearchAsync(ChangeEventArgs args)
    {
        _term = args.Value?.ToString() ?? string.Empty;
        return OnSearch.InvokeAsync(_term);
    }

    private Task SelectAsync(ChangeEventArgs args) =>
        ValueChanged.InvokeAsync(int.TryParse(args.Value?.ToString(), out var id) ? id : 0);
}
