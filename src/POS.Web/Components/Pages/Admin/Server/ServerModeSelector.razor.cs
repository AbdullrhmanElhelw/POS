using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Web.Configuration;

namespace POS.Web.Components.Pages.Admin.Server;

public partial class ServerModeSelector
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public TerminalMode Mode { get; set; }
    [Parameter] public EventCallback<TerminalMode> OnModeChange { get; set; }
}
