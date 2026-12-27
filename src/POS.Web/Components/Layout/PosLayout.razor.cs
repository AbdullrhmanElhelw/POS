using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Layout;

public partial class PosLayout
{
    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private bool _drawerOpen;

    private Action ToggleDrawerAction => ToggleDrawer;

    private void ToggleDrawer() => _drawerOpen = !_drawerOpen;

    private void CloseDrawer() => _drawerOpen = false;

    private void HandleKeyDown(KeyboardEventArgs e)
    {
        if (e.Key == "Escape" && _drawerOpen)
        {
            _drawerOpen = false;
        }
    }
}
