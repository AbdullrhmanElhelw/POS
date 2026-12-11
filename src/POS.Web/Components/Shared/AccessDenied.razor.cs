using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Shared;

/// <summary>Redirects anonymous visitors to the login page; tells signed-in users they lack permission.</summary>
public partial class AccessDenied
{
    private bool _isAuthenticated;

    [CascadingParameter]
    private Task<AuthenticationState> AuthenticationState { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        var state = await AuthenticationState;
        _isAuthenticated = state.User.Identity?.IsAuthenticated == true;

        if (!_isAuthenticated)
        {
            var returnUrl = Uri.EscapeDataString("/" + Navigation.ToBaseRelativePath(Navigation.Uri));
            Navigation.NavigateTo($"login?returnUrl={returnUrl}", forceLoad: true);
        }
    }
}
