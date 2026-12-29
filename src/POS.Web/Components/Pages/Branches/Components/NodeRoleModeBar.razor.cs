using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Domain.Settings;

namespace POS.Web.Components.Pages.Branches.Components;

public partial class NodeRoleModeBar
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public SystemNodeRole Role { get; set; }
    [Parameter] public bool Saving { get; set; }
    [Parameter] public EventCallback<SystemNodeRole> OnRoleSelected { get; set; }

    private Task SelectAsync(SystemNodeRole role) =>
        role == Role ? Task.CompletedTask : OnRoleSelected.InvokeAsync(role);
}
