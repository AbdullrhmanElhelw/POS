using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace POS.Web.Components.Layout;

/// <summary>
/// A sidebar link that is active for its own route and the routes nested under it, except those listed in
/// <see cref="Exclude"/>, so that exactly one item is highlighted on every page.
/// </summary>
public partial class NavItem : IDisposable
{
    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Parameter, EditorRequired]
    public string Href { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public string Icon { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public string Text { get; set; } = string.Empty;

    /// <summary>A nested route that has its own sidebar item and must not light up this one.</summary>
    [Parameter]
    public string? Exclude { get; set; }

    private bool IsActive
    {
        get
        {
            var path = Navigation.ToBaseRelativePath(Navigation.Uri).Split('?', '#')[0].Trim('/');
            if (Exclude is not null && Matches(path, Exclude))
            {
                return false;
            }

            return Matches(path, Href);
        }
    }

    protected override void OnInitialized() => Navigation.LocationChanged += OnLocationChanged;

    public void Dispose() => Navigation.LocationChanged -= OnLocationChanged;

    private static bool Matches(string path, string href) =>
        path.Equals(href, StringComparison.OrdinalIgnoreCase)
        || path.StartsWith(href + "/", StringComparison.OrdinalIgnoreCase);

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e) =>
        InvokeAsync(StateHasChanged);
}
