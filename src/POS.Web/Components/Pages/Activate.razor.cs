using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Web.Licensing;

namespace POS.Web.Components.Pages;

public partial class Activate
{
    private string? _errorKey;

    [SupplyParameterFromForm]
    private ActivateInput? Input { get; set; }

    [Inject]
    private ProductLicenseService LicenseService { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override void OnInitialized()
    {
        Input ??= new ActivateInput();
        if (LicenseService.GetStatus().IsValid)
        {
            Navigation.NavigateTo("/login", forceLoad: true);
        }
    }

    private void SubmitAsync()
    {
        var status = LicenseService.Activate(Input?.ProductKey);
        if (status.IsValid)
        {
            Navigation.NavigateTo("/login", forceLoad: true);
            return;
        }

        _errorKey = status.ErrorKey ?? "License.Invalid";
    }

    private sealed class ActivateInput
    {
        public string? ProductKey { get; set; }
    }
}
