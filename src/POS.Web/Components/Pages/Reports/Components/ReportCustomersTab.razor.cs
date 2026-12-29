using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Reports.Components;

public partial class ReportCustomersTab
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<CustomerReportRowDto> Customers { get; set; } = [];
}
