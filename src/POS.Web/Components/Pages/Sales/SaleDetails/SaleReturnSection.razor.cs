using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Domain.Sales;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Sales.SaleDetails;

public partial class SaleReturnSection
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<ReturnLineModel> Lines { get; set; } = [];
    [Parameter] public bool HasCustomer { get; set; }
    [Parameter] public RefundMethod RefundMethod { get; set; }
    [Parameter] public EventCallback<RefundMethod> RefundMethodChanged { get; set; }
    [Parameter] public string? ReturnReason { get; set; }
    [Parameter] public EventCallback<string?> ReturnReasonChanged { get; set; }
    [Parameter] public bool Returning { get; set; }
    [Parameter] public IReadOnlyList<string> Errors { get; set; } = [];
    [Parameter] public EventCallback OnSubmitReturn { get; set; }

    private Task OnRefundMethodChanged(ChangeEventArgs e) =>
        Enum.TryParse<RefundMethod>(e.Value?.ToString(), out var method)
            ? RefundMethodChanged.InvokeAsync(method)
            : Task.CompletedTask;
}
