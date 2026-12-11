using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Purchasing;
using POS.Application.Modules.Purchasing.Orders.Commands.ApprovePurchaseOrder;
using POS.Application.Modules.Purchasing.Orders.Commands.CancelPurchaseOrder;
using POS.Application.Modules.Purchasing.Orders.Commands.ReceivePurchaseOrder;
using POS.Application.Modules.Purchasing.Orders.Queries.GetPurchaseOrder;
using POS.Domain.Purchasing;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Purchasing;

public partial class PurchaseDetail
{
    private List<ReceiveLineModel> _receiveLines = [];
    private PurchaseOrderDto? _order;
    private IReadOnlyList<string> _errors = [];
    private string? _invoiceNumber;
    private bool _notFound;
    private bool _saving;

    [Parameter]
    public int Id { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private bool CanReceive => _order?.Status is PurchaseOrderStatus.Approved or PurchaseOrderStatus.PartiallyReceived;

    protected override Task InitializeAsync() => LoadAsync();

    private Task ApproveAsync() => RunAsync(() => Sender.Send(new ApprovePurchaseOrderCommand(Id)));

    private Task CancelAsync() => RunAsync(() => Sender.Send(new CancelPurchaseOrderCommand(Id)));

    private Task ReceiveAsync() => RunAsync(async () =>
    {
        var result = await Sender.Send(new ReceivePurchaseOrderCommand
        {
            OrderId = Id,
            SupplierInvoiceNumber = _invoiceNumber,
            Lines = _receiveLines.Select(l => new ReceivedLineInput(l.ProductId, l.Quantity)).ToList(),
        });

        _invoiceNumber = result.IsSuccess ? null : _invoiceNumber;
        return result;
    });

    private async Task RunAsync(Func<Task<POS.Application.Common.Results.Result>> action)
    {
        if (_saving)
        {
            return;
        }

        _saving = true;
        try
        {
            var result = await action();
            await LoadAsync();
            _errors = result.Errors;
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task LoadAsync()
    {
        var result = await Sender.Send(new GetPurchaseOrderQuery(Id));
        _notFound = !result.IsSuccess;
        _order = result.Value;
        _errors = [];
        _receiveLines = _order?.Items
            .Where(i => i.RemainingQuantity > 0)
            .Select(i => new ReceiveLineModel { ProductId = i.ProductId, Remaining = i.RemainingQuantity, Quantity = i.RemainingQuantity })
            .ToList() ?? [];
    }
}
