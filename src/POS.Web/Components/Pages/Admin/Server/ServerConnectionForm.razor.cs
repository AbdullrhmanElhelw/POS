using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Web.Configuration;

namespace POS.Web.Components.Pages.Admin.Server;

public partial class ServerConnectionForm
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public ServerConnectionOptions Options { get; set; } = new();
    [Parameter] public bool Busy { get; set; }
    [Parameter] public EventCallback OnTest { get; set; }
    [Parameter] public EventCallback OnSave { get; set; }
}
