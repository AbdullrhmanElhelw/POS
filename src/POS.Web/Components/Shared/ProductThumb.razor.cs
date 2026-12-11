using Microsoft.AspNetCore.Components;

namespace POS.Web.Components.Shared;

/// <summary>A small product picture, or a neutral placeholder when the product has none.</summary>
public partial class ProductThumb
{
    [Parameter]
    public string? FileName { get; set; }

    [Parameter]
    public string Alt { get; set; } = string.Empty;

    [Parameter]
    public string Size { get; set; } = "h-10 w-10";
}
