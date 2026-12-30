using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Localization;
using POS.Infrastructure.Identity;

namespace POS.Web.Components.Layout;

public partial class NavMenu
{
    private string? _logo;
    private string? _name;
    private bool _isDailyMode;
    private HashSet<string> _granted = new(StringComparer.Ordinal);

    [CascadingParameter]
    private Task<AuthenticationState>? AuthState { get; set; }

    [Inject]
    private POS.Application.Modules.Sales.ISalesSettings Settings { get; set; } = default!;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        var s = await Settings.GetAsync(CancellationToken.None);
        _logo = s.LogoFileName;
        _name = s.BusinessName;
        _isDailyMode = s.WorkMode == POS.Domain.Settings.WorkMode.DailyClose;
    }

    protected override async Task OnParametersSetAsync()
    {
        var s = await Settings.GetAsync(CancellationToken.None);
        _logo = s.LogoFileName;
        _name = s.BusinessName;
        _isDailyMode = s.WorkMode == POS.Domain.Settings.WorkMode.DailyClose;

        if (AuthState is null)
        {
            _granted = new(StringComparer.Ordinal);
            return;
        }

        var state = await AuthState;
        _granted = state.User
            .FindAll(PermissionClaim.Type)
            .Select(c => c.Value)
            .ToHashSet(StringComparer.Ordinal);
    }

    private bool HasAny(params string[] permissions) => permissions.Any(_granted.Contains);
}
