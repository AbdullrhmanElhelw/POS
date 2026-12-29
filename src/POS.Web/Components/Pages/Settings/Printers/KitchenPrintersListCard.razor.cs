using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Printing;

namespace POS.Web.Components.Pages.Settings.Printers;

public partial class KitchenPrintersListCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<KitchenPrinterDto> Printers { get; set; } = [];
    [Parameter] public EventCallback OnNewPrinter { get; set; }
    [Parameter] public EventCallback<KitchenPrinterDto> OnEditPrinter { get; set; }
    [Parameter] public EventCallback<KitchenPrinterDto> OnDeletePrinter { get; set; }
}
