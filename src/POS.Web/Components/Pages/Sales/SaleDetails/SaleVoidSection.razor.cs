using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Sales;
using POS.Domain.Sales;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Sales.SaleDetails;

public partial class SaleVoidSection
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public SaleStatus Status { get; set; }
    [Parameter] public bool HasReturns { get; set; }
    [Parameter] public string? Reason { get; set; }
    [Parameter] public EventCallback<string?> ReasonChanged { get; set; }
    [Parameter] public bool Voiding { get; set; }
    [Parameter] public IReadOnlyList<string> Errors { get; set; } = [];
    [Parameter] public EventCallback OnRequestVoid { get; set; }

    [Parameter] public IReadOnlyList<VoidLineModel> PartialVoidLines { get; set; } = [];
    [Parameter] public IReadOnlyList<SaleVoidItemDto>? VoidItems { get; set; }
    [Parameter] public string? PartialReason { get; set; }
    [Parameter] public EventCallback<string?> PartialReasonChanged { get; set; }
    [Parameter] public bool PartialVoiding { get; set; }
    [Parameter] public IReadOnlyList<string> PartialErrors { get; set; } = [];
    [Parameter] public EventCallback OnSubmitPartialVoid { get; set; }
}
