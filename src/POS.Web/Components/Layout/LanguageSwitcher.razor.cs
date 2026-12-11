using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Layout;

public partial class LanguageSwitcher
{
    private static readonly (string Code, string ResourceKey)[] Languages =
    [
        ("ar", "Lang.Arabic"),
        ("en", "Lang.English"),
    ];

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private static bool IsCurrent(string code) =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == code;

    // A full page load (rel="external" on the link) on purpose: the server re-reads the culture cookie and the whole page re-renders in the new language and direction.
    private string SwitchUrl(string code)
    {
        var returnUrl = "/" + Navigation.ToBaseRelativePath(Navigation.Uri);
        return $"/culture/set?culture={code}&returnUrl={Uri.EscapeDataString(returnUrl)}";
    }
}
