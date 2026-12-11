using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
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

    private void OnLocationChanged(object? sender, LocationChangedEventArgs args)
    {
        if (!_mobileNavigationOpen)
        {
            return;
        }

        _ = InvokeAsync(() =>
        {
            _mobileNavigationOpen = false;
            StateHasChanged();
        });
    }

    public void Dispose() => Navigation.LocationChanged -= OnLocationChanged;

    private static string Initial(string? name) => string.IsNullOrEmpty(name) ? "?" : name[..1];
}
