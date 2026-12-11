using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Shared;

public partial class Pager
{
    private static readonly int[] PageSizes = [10, 20, 50, 100];

    [Parameter, EditorRequired]
    public int Page { get; set; }

    [Parameter, EditorRequired]
    public int PageSize { get; set; }

    [Parameter, EditorRequired]
    public int TotalCount { get; set; }

    [Parameter, EditorRequired]
    public int TotalPages { get; set; }

    [Parameter, EditorRequired]
    public EventCallback<int> OnPageChanged { get; set; }

    [Parameter, EditorRequired]
    public EventCallback<int> OnPageSizeChanged { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private Task GoToAsync(int page) => OnPageChanged.InvokeAsync(page);

    private Task OnPageSizeChangedAsync(ChangeEventArgs args) =>
        OnPageSizeChanged.InvokeAsync(int.Parse(args.Value?.ToString() ?? PageSize.ToString()));
}
