using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Shared;

public partial class StatusBadge
{
    [Parameter]
    public bool Active { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;
}
