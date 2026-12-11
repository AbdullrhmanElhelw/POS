using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Web.Models;
using POS.Web.Security;

namespace POS.Web.Components.Pages;

public partial class Login
{
    private string? _errorKey;

    [SupplyParameterFromForm]
    private LoginInput? Input { get; set; }

    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    [Inject]
    private ISignInService SignInService { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override void OnInitialized() => Input ??= new LoginInput();

    private async Task SubmitAsync()
    {
        var outcome = await SignInService.SignInAsync(Input!.UserName, Input.Password, Input.RememberMe);

        if (outcome == SignInOutcome.Succeeded)
        {
            Navigation.NavigateTo(IsLocal(ReturnUrl) ? ReturnUrl! : "/dashboard", forceLoad: true);
            return;
        }

        _errorKey = outcome switch
        {
            SignInOutcome.LockedOut => "Login.LockedOut",
            SignInOutcome.Inactive => "Login.Inactive",
            _ => "Login.Invalid",
        };
    }

    private static bool IsLocal(string? url) =>
        !string.IsNullOrEmpty(url)
        && url[0] == '/'
        && (url.Length == 1 || (url[1] != '/' && url[1] != '\\'));
}
