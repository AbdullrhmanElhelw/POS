using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Layout;

public partial class PosLayout
{
    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;
}
