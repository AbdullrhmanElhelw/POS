using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using POS.Application.Modules.Printing;
using POS.Application.Modules.Printing.Commands;
using POS.Application.Modules.Sales;
using POS.Application.Modules.Sales.Sales.Commands.ReturnSale;
using POS.Application.Modules.Sales.Sales.Commands.VoidSale;
using POS.Application.Modules.Sales.Sales.Commands.VoidSaleItems;
using POS.Application.Modules.Sales.Sales.Queries.GetSale;
using POS.Application.Modules.Settings;
using POS.Application.Modules.Settings.Queries.GetBusinessSettings;
using POS.Domain.Sales;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Sales;

public partial class SaleDetail
{
    private SaleDto? _sale;
    private BusinessSettingsDto? _settings;
    private bool _notFound;
    private bool _printing;
    private bool _printingKitchen;
    private bool _returning;
    private List<ReturnLineModel> _returnLines = [];
    private IReadOnlyList<string> _returnErrors = [];
    private RefundMethod _refundMethod = RefundMethod.Cash;
    private string? _returnReason;
    private string? _voidReason;
    private bool _voiding;
    private bool _confirmVoid;
    private IReadOnlyList<string> _voidErrors = [];
    private List<VoidLineModel> _voidLines = [];
    private string? _partialVoidReason;
    private bool _partialVoiding;
    private IReadOnlyList<string> _partialVoidErrors = [];
    private bool _prepPreviewOpen;
    private IReadOnlyList<KitchenTicketPreviewDto> _prepPreviewTickets = [];

    [Inject]
    private IKitchenPrinterRoutingService KitchenRouting { get; set; } = default!;

    [Parameter]
    public int Id { get; set; }

    [SupplyParameterFromQuery(Name = "autoprint")]
    public int? AutoPrint { get; set; }

    private bool _autoPrinted;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private IJSRuntime Js { get; set; } = default!;

    protected override Task ParametersChangedAsync() => LoadAsync();

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!_autoPrinted && AutoPrint == 1 && _sale is not null)
        {
            _autoPrinted = true;
            await PrintAsync();
        }
    }

    private async Task LoadAsync()
    {
        _settings = (await Sender.Send(new GetBusinessSettingsQuery())).Value;
        var sale = await Sender.Send(new GetSaleQuery(Id));
        _notFound = !sale.IsSuccess;
        _sale = sale.Value;
        _returnLines = _sale?.Items
            .Where(i => i.RemainingQuantity > 0)
            .Select(i => new ReturnLineModel { ProductId = i.ProductId, ProductName = i.ProductName, Remaining = i.RemainingQuantity })
            .ToList() ?? [];
        _voidLines = _sale?.Items
            .Where(i => i.RemainingQuantity > 0)
            .Select(i => new VoidLineModel { ProductId = i.ProductId, ProductName = i.ProductName, Remaining = i.RemainingQuantity })
            .ToList() ?? [];
    }

    private async Task VoidPartialAsync()
    {
        if (_partialVoiding)
        {
            return;
        }

        _partialVoiding = true;
        try
        {
            var result = await Sender.Send(new VoidSaleItemsCommand
            {
                SaleId = Id,
                Reason = _partialVoidReason,
                Lines = _voidLines
                    .Where(l => l.Quantity > 0)
                    .Select(l => new VoidSaleItemRequest(l.ProductId, l.Quantity))
                    .ToList(),
            });

            _partialVoidErrors = result.Errors;
            if (result.IsSuccess)
            {
                Toasts.Success(L["Sales.Void.PartialDone"]);
                _partialVoidReason = null;
                await LoadAsync();
            }
        }
        finally
        {
            _partialVoiding = false;
        }
    }

    private async Task VoidAsync()
    {
        _confirmVoid = false;
        if (_voiding)
        {
            return;
        }

        _voiding = true;
        try
        {
            var result = await Sender.Send(new VoidSaleCommand(Id, _voidReason));
            _voidErrors = result.Errors;
            if (result.IsSuccess)
            {
                Toasts.Success(L["Sales.Void.Done"]);
                _voidReason = null;
                await LoadAsync();
                if (_settings?.PrintOrderAfterVoid == true)
                {
                    await PrintAsync();
                }
            }
        }
        finally
        {
            _voiding = false;
        }
    }

    private async Task ReturnAsync()
    {
        if (_returning)
        {
            return;
        }

        _returning = true;
        try
        {
            var result = await Sender.Send(new ReturnSaleCommand
            {
                SaleId = Id,
                Method = _refundMethod,
                Reason = _returnReason,
                Lines = _returnLines.Select(l => new ReturnLineRequest(l.ProductId, l.Quantity, l.Restock)).ToList(),
            });

            _returnErrors = result.Errors;
            if (result.IsSuccess)
            {
                _returnReason = null;
                await LoadAsync();
            }
        }
        finally
        {
            _returning = false;
        }
    }

    private async Task PrintAsync() => await Js.InvokeVoidAsync("print");

    private async Task OpenPrepPreviewAsync()
    {
        if (_sale is null)
        {
            return;
        }

        var arabic = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
        _prepPreviewTickets = await KitchenRouting.PreviewSaleTicketsAsync(_sale, arabic);
        _prepPreviewOpen = true;
    }

    private async Task PrintKitchenAsync()
    {
        if (_sale is null || _printingKitchen)
        {
            return;
        }

        _printingKitchen = true;
        try
        {
            var arabic = (_settings?.KitchenReceiptLang ?? "ar") == "ar";
            var result = await Sender.Send(new PrintSaleReceiptCommand(Id, arabic, PrintReceipt: false, PrintKitchen: true));
            if (result.IsSuccess)
            {
                Toasts.Success(L["Pos.KitchenPrinted"]);
            }
            else if (result.Errors.Contains(POS.Application.Modules.Printing.PrinterException.NotConfigured))
            {
                await OpenPrepPreviewAsync();
            }
            else
            {
                Toasts.Error(string.Join(" ", result.Errors.Select(e => L[e].Value)));
            }
        }
        finally
        {
            _printingKitchen = false;
        }
    }

    /// <summary>Prints on the thermal printer through the server. If that fails, the browser print dialog is still available.</summary>
    private async Task PrintThermalAsync()
    {
        _printing = true;
        try
        {
            var arabic = (_settings?.CustomerReceiptLang ?? "ar") == "ar";
            var result = await Sender.Send(new PrintSaleReceiptCommand(Id, arabic));
            if (result.IsSuccess)
            {
                Toasts.Success(L["Printer.Printed"]);
            }
            else
            {
                Toasts.Error(string.Join(" ", result.Errors.Select(e => L[e].Value)) + " " + L["Printer.UseBrowser"]);
            }
        }
        finally
        {
            _printing = false;
        }
    }
}
