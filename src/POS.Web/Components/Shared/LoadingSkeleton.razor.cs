using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Shared;

/// <summary>Grey placeholder rows shown while a list loads.</summary>
public partial class LoadingSkeleton
{
    [Parameter]
    public int Rows { get; set; } = 6;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;
}
