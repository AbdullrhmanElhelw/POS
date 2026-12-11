using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Layout;

public partial class MainLayout
{
    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private bool _sidebarCollapsed;
    private bool _mobileNavigationOpen;

    private string SidebarToggleText => L[_sidebarCollapsed ? "Nav.Expand" : "Nav.Collapse"].Value;

    protected override void OnInitialized() => Navigation.LocationChanged += OnLocationChanged;

    private void ToggleSidebar() => _sidebarCollapsed = !_sidebarCollapsed;

    private void ToggleMobileNavigation() => _mobileNavigationOpen = !_mobileNavigationOpen;

    private void CloseMobileNavigation() => _mobileNavigationOpen = false;

    private void HandleLayoutKeyDown(KeyboardEventArgs args)
    {
        if (args.Key == "Escape")
        {
            CloseMobileNavigation();
        }
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs args)
    {
        _ = InvokeAsync(() =>
        {
            if (_mobileNavigationOpen)
            {
                _mobileNavigationOpen = false;
                StateHasChanged();
            }
        });
    }

    public void Dispose() => Navigation.LocationChanged -= OnLocationChanged;

    private static string Initial(string? name) => string.IsNullOrEmpty(name) ? "?" : name[..1];
}
