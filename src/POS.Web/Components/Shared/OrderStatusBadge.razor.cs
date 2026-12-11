using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Domain.Purchasing;

namespace POS.Web.Components.Shared;

public partial class OrderStatusBadge
{
    [Parameter, EditorRequired]
    public PurchaseOrderStatus Status { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private string BadgeClass => Status switch
    {
        PurchaseOrderStatus.Approved => "badge badge-amber",
        PurchaseOrderStatus.PartiallyReceived => "badge badge-amber",
        PurchaseOrderStatus.Received => "badge badge-green",
        PurchaseOrderStatus.Cancelled => "badge badge-red",
        _ => "badge badge-gray",
    };
}
