using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using POS.Application.Modules.Printing;

namespace POS.Web.Components.Shared;

public partial class PrepTicketsPreviewModal
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;
    [Inject] private IJSRuntime Js { get; set; } = default!;

    [Parameter] public string Title { get; set; } = string.Empty;
    [Parameter] public string? Subtitle { get; set; }
    [Parameter] public IReadOnlyList<KitchenTicketPreviewDto> Tickets { get; set; } = [];
    [Parameter] public EventCallback OnClose { get; set; }

    private async Task PrintPreviewAsync() => await Js.InvokeVoidAsync("print");
}
