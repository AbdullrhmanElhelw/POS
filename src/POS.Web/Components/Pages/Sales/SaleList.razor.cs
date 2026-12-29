using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using POS.Application.Common.Paging;
using POS.Application.Modules.Printing.Commands;
using POS.Application.Modules.Sales;
using POS.Application.Modules.Sales.Sales.Queries.SearchSales;
using POS.Application.Modules.Settings;
using POS.Domain.Sales;
using POS.Domain.Settings;

namespace POS.Web.Components.Pages.Sales;

public partial class SaleList
{
    private PagedResult<SaleListItemDto>? _page;
    private IReadOnlyList<string> _errors = [];
    private string? _term;
    private OrderType? _orderType;
    private int _pageNumber = 1;
    private int _pageSize = 20;

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;
    [Inject] private BusinessSettingsProvider BusinessSettings { get; set; } = default!;
    [Inject] private POS.Web.Configuration.ServerConnectionService TerminalConnection { get; set; } = default!;
    [Inject] private IJSRuntime Js { get; set; } = default!;

    protected override Task InitializeAsync() => LoadAsync();

    private async Task SearchAsync()
    {
        _pageNumber = 1;
        await LoadAsync();
    }

    private async Task SelectOrderTypeAsync(OrderType? orderType)
    {
        _orderType = orderType;
        _pageNumber = 1;
        await LoadAsync();
    }

    private async Task GoToPageAsync(int page)
    {
        _pageNumber = page;
        await LoadAsync();
    }

    private async Task ChangePageSizeAsync(int pageSize)
    {
        _pageSize = pageSize;
        _pageNumber = 1;
        await LoadAsync();
    }

    private async Task PrintSaleAsync(int saleId)
    {
        var settings = await BusinessSettings.GetAsync(CancellationToken.None);
        var terminal = TerminalConnection.LoadCurrent();
        var effectiveMode = terminal.UseLocalReceiptPrinter ? terminal.ReceiptPrinterMode : settings.PrinterMode;
        if (effectiveMode != PrinterMode.Browser)
        {
            var arabic = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
            var print = await Sender.Send(new PrintSaleReceiptCommand(
                saleId,
                arabic,
                terminal.UseLocalReceiptPrinter ? terminal.ReceiptPrinterMode : null,
                terminal.UseLocalReceiptPrinter ? terminal.ReceiptPrinterTarget : null));
            if (!print.IsSuccess)
            {
                Toasts.Error(string.Join(" ", print.Errors.Select(e => L[e].Value)));
            }
            else
            {
                Toasts.Success(L["Common.Saved"]);
            }
        }
        else
        {
            await Js.InvokeVoidAsync("posPrintSilent", $"sales/{saleId}?autoprint=1");
        }
    }

    private async Task LoadAsync()
    {
        var result = await Sender.Send(new SearchSalesQuery
        {
            Term = _term,
            OrderType = _orderType,
            Page = _pageNumber,
            PageSize = _pageSize
        });
        _errors = result.Errors;
        _page = result.Value;
    }
}
