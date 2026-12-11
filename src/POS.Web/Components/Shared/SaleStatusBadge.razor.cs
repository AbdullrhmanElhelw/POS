using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Domain.Sales;

namespace POS.Web.Components.Shared;

public partial class SaleStatusBadge
{
    [Parameter, EditorRequired]
    public SaleStatus Status { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private string BadgeClass => Status switch
    {
        SaleStatus.Returned => "badge badge-red",
        SaleStatus.Cancelled => "badge badge-red",
        SaleStatus.PartiallyReturned => "badge badge-amber",
        _ => "badge badge-green",
    };
}
