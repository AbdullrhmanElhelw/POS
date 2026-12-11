using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Pages;

public partial class NotFound
{
    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;
}
