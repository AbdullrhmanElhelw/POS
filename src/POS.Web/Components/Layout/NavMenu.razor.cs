using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Layout;

public partial class NavMenu
{
    private string? _logo;
    private string? _name;

    [Inject]
    private POS.Application.Modules.Sales.ISalesSettings Settings { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        var s = await Settings.GetAsync(CancellationToken.None);
        _logo = s.LogoFileName;
        _name = s.BusinessName;
    }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;
}
