using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Cash;
using POS.Application.Modules.Cash.Shifts.Queries.GetMyOpenShift;
using POS.Application.Modules.Catalog.Lookups.Management;
using POS.Application.Modules.Catalog.Products;
using POS.Application.Modules.Catalog.Products.Queries.SearchProducts;
using POS.Application.Modules.Customers;
using POS.Application.Modules.Customers.Customers.Queries.SearchCustomers;
using POS.Application.Modules.Inventory.Stock.Queries.GetWarehouseStock;
using POS.Application.Modules.Inventory.Warehouses;
using POS.Application.Modules.Inventory.Warehouses.Queries.ListWarehouses;
using POS.Application.Modules.Sales;
using POS.Application.Modules.Sales.Sales.Commands.CreateSale;
using POS.Application.Modules.Sales.Sales.Queries.GetSale;
using POS.Domain.Sales;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Sales;

/// <summary>
/// The cashier screen. It collects input and shows totals computed by <see cref="SaleTotals"/>;
/// the sale itself is validated and executed by <see cref="CreateSaleCommand"/>.
/// </summary>
public partial class Pos : IAsyncDisposable
{
    [Inject] private IJSRuntime Js { get; set; } = default!;

    private DotNetObjectReference<Pos>? _self;

    private readonly List<PosCartLine> _cart = [];
    private readonly List<List<PosCartLine>> _held = [];
    private IReadOnlyList<ProductDto> _products = [];
    private IReadOnlyList<CustomerDto> _customers = [];
    private IReadOnlyList<WarehouseDto> _warehouses = [];
    private IReadOnlyList<LookupRow> _categories = [];
    private IReadOnlyList<string> _errors = [];
    private CashShiftDto? _shift;
    private IReadOnlyDictionary<int, decimal> _stock = new Dictionary<int, decimal>();

    private string _term = string.Empty;
    private int? _categoryId;
    private int _customerId;
    private int _warehouseId;
    private decimal _invoiceDiscount;
    private decimal _cash;
    private bool _cashEdited;
    private decimal _card;
    private decimal _credit;
    private PayMethod _method = PayMethod.Cash;
    private string _currency = string.Empty;
    private POS.Application.Modules.Settings.CurrencyFormat _format = POS.Application.Modules.Settings.CurrencyFormat.Default;
    private string _businessName = string.Empty;
    private string? _logo;
    private bool _loaded;
    private bool _saving;
    private bool _confirmClear;
    private readonly HashSet<int> _discountOpen = new();
    private SaleDone? _done;
    private Guid _submissionId = Guid.NewGuid();
    private static readonly decimal[] QuickCash = [50, 100, 200, 500];

    private enum PayMethod { Cash, Card, Credit, Split }

    private sealed record SaleDone(int Id, string Number, decimal Total, decimal Change);

    [Inject]
    private POS.Application.Modules.Settings.BusinessSettingsProvider BusinessSettings { get; set; } = default!;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private ISalesSettings Settings { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private decimal _taxRatePercent;

    private SaleTotals Totals => SaleTotals.Calculate(
        _cart.Select(l => new PricedLine(l.Quantity, l.UnitPrice, l.Discount, l.TaxRatePercent)), _invoiceDiscount, _taxRatePercent);

    private decimal CardAmount => _method switch { PayMethod.Card => Totals.Total, PayMethod.Split => _card, _ => 0 };

    private decimal CreditAmount => _method switch { PayMethod.Credit => Totals.Total, PayMethod.Split => _credit, _ => 0 };

    private decimal CashDue => Totals.Total - CardAmount - CreditAmount;

    /// <summary>Cash received. Until the cashier types an amount it follows what is still due, so a plain sale needs no typing.</summary>
    private decimal Cash
    {
        get => _method is PayMethod.Card or PayMethod.Credit ? 0 : _cashEdited ? _cash : (_cart.Count == 0 ? 0 : Math.Max(0, CashDue));
        set { _cash = value; _cashEdited = true; }
    }

    private decimal Short => _cart.Count == 0 ? 0 : Math.Max(0, CashDue - Cash);

    private decimal Change => Math.Max(0, Cash - Math.Max(0, CashDue));

    private bool NeedsCustomer => CreditAmount > 0 && _customerId == 0;

    private bool CanCheckout => !_saving && _cart.Count > 0 && Short <= 0 && !NeedsCustomer;

    private bool HintIsProblem => _cart.Count == 0 || Short > 0 || NeedsCustomer;

    /// <summary>One plain sentence that says what to do next (or why the big button is off).</summary>
    private string Hint =>
        _cart.Count == 0 ? L["Pos.Hint.AddItems"]
        : NeedsCustomer ? L["Pos.Hint.PickCustomer"]
        : Short > 0 ? string.Format(L["Pos.Hint.Short"].Value, Num(Short))
        : Change > 0 ? $"{L["Pos.Change"]}: {Num(Change)}"
        : L["Pos.Hint.Ready"];

    private static string Initial(string? name) => string.IsNullOrEmpty(name) ? "?" : name[..1];

    private string Money(decimal amount) => _format.Format(amount);

    private string Num(decimal amount) => _format.Number(amount);

    private string ChipClass(int? id) => id == _categoryId ? "pos-chip pos-chip-on" : "pos-chip";

    private string MethodClass(PayMethod method) => method == _method ? "pos-method pos-method-on" : "pos-method";

    private string StepClass(int step)
    {
        var current = _done is not null ? 3 : _cart.Count == 0 ? 1 : 2;
        return step == current ? "pos-step pos-step-on" : step < current ? "pos-step pos-step-done" : "pos-step";
    }

    private decimal StockOf(int productId) => _stock.GetValueOrDefault(productId);

    private static string StockBadge(decimal stock) => stock <= 0 ? "pos-stock pos-stock-out" : stock <= 5 ? "pos-stock pos-stock-low" : "pos-stock pos-stock-ok";

    private string StockText(decimal stock) => stock <= 0 ? L["Pos.Stock.Out"] : stock <= 5 ? $"{L["Pos.Stock.Low"]} {stock:0.##}" : $"{L["Pos.Stock.In"]} {stock:0.##}";

    protected override async Task InitializeAsync()
    {
        var business = await Settings.GetAsync(CancellationToken.None);
        _taxRatePercent = business.TaxRatePercent;
        _currency = business.CurrencySymbol;
        _format = POS.Application.Modules.Settings.CurrencyFormat.From(business);
        var details = await BusinessSettings.GetAsync(CancellationToken.None);
        _businessName = details.BusinessName;
        _logo = details.LogoFileName;
        var shift = await Sender.Send(new GetMyOpenShiftQuery());
        _shift = shift.Value;
        if (_shift is not null)
        {
            _warehouses = (await Sender.Send(new ListWarehousesQuery(IncludeInactive: false))).Value ?? [];
            _warehouseId = _warehouses.FirstOrDefault()?.Id ?? 0;
            _customers = (await Sender.Send(new SearchCustomersQuery { PageSize = SearchCustomersQuery.MaxPageSize })).Value?.Items ?? [];
            _categories = (await Sender.Send(new ListLookupsQuery(LookupKind.Category))).Value ?? [];
            await SearchAsync();
        }

        _loaded = true;
    }

    private async Task SearchAsync()
    {
        var result = await Sender.Send(new SearchProductsQuery { Term = _term, CategoryId = _categoryId, PageSize = 60 });
        _products = result.Value?.Items ?? [];
        await LoadStockAsync();
    }

    private async Task SelectCategoryAsync(int? id)
    {
        _categoryId = id;
        await SearchAsync();
    }

    /// <summary>Quantity on hand in the selected warehouse, shown on each product card.</summary>
    private async Task LoadStockAsync()
    {
        if (_warehouseId == 0 || _products.Count == 0)
        {
            _stock = new Dictionary<int, decimal>();
            return;
        }

        _stock = (await Sender.Send(new GetWarehouseStockQuery(_warehouseId, _products.Select(p => p.Id).ToList()))).Value
            ?? new Dictionary<int, decimal>();
    }

    private async Task OnSearchKeyDown(KeyboardEventArgs args)
    {
        if (args.Key != "Enter" || _products.Count == 0)
        {
            return;
        }

        Add(_products[0]);
        _term = string.Empty;
        await SearchAsync();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _self = DotNetObjectReference.Create(this);
            await Js.InvokeVoidAsync("posShortcuts.register", _self);
        }
    }

    /// <summary>Called from the page-wide key listener (works even when focus is inside an input).</summary>
    [JSInvokable]
    public async Task OnShortcut(string key)
    {
        switch (key)
        {
            case "F9":
                if (_done is null)
                {
                    await CheckoutAsync();
                }
                break;
            case "F8":
                Hold();
                break;
        }

        StateHasChanged();
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            await Js.InvokeVoidAsync("posShortcuts.unregister");
        }
        catch (Exception ex) when (ex is JSDisconnectedException or InvalidOperationException or TaskCanceledException)
        {
            // The circuit is already gone; nothing to unhook.
        }

        _self?.Dispose();
    }

    private void Add(ProductDto product)
    {
        var existing = _cart.FirstOrDefault(l => l.ProductId == product.Id);
        if (existing is not null)
        {
            existing.Quantity += 1;
            return;
        }

        _cart.Add(new PosCartLine
        {
            ProductId = product.Id, Name = product.Name, Sku = product.Sku, UnitSymbol = product.UnitSymbol, UnitPrice = product.SellingPrice,
            TaxRatePercent = product.TaxRatePercent, DiscountAllowed = product.DiscountAllowed,
        });
    }

    private void Adjust(PosCartLine line, decimal delta)
    {
        line.Quantity += delta;
        if (line.Quantity <= 0)
        {
            _cart.Remove(line);
        }
    }

    private void SetQuantity(PosCartLine line, ChangeEventArgs args)
    {
        if (decimal.TryParse(args.Value?.ToString(), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var quantity) && quantity > 0)
        {
            line.Quantity = quantity;
        }
    }

    private void SetLineDiscount(PosCartLine line, ChangeEventArgs args) =>
        line.Discount = decimal.TryParse(args.Value?.ToString(), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var discount) ? discount : 0;

    private void Remove(PosCartLine line) => _cart.Remove(line);

    private void ConfirmClear()
    {
        _confirmClear = false;
        ClearCart();
    }

    private void ClearCart()
    {
        _cart.Clear();
        ResetPayment();
    }

    private void Hold()
    {
        if (_cart.Count == 0)
        {
            return;
        }

        _held.Add(_cart.Select(l => l.Copy()).ToList());
        ClearCart();
    }

    private void Resume(int index)
    {
        if (_cart.Count > 0)
        {
            Hold();
            index = Math.Min(index, _held.Count - 1);
        }

        _cart.AddRange(_held[index]);
        _held.RemoveAt(index);
    }

    private void SetMethod(PayMethod method)
    {
        _method = method;
        _cashEdited = false;
        if (method != PayMethod.Split)
        {
            _card = _credit = 0;
        }
    }

    private void NewSale()
    {
        _done = null;
        _submissionId = Guid.NewGuid();
        _method = PayMethod.Cash;
        _term = string.Empty;
    }

    private void PayExact() => Cash = Math.Max(0, CashDue);

    private void ResetPayment()
    {
        _cash = _card = _credit = _invoiceDiscount = 0;
        _cashEdited = false;
        _method = PayMethod.Cash;
    }

    private async Task CheckoutAsync()
    {
        if (_saving || _cart.Count == 0 || Short > 0)
        {
            return;
        }

        _saving = true;
        try
        {
            var result = await Sender.Send(new CreateSaleCommand
            {
                WarehouseId = _warehouseId,
                CustomerId = _customerId == 0 ? null : _customerId,
                Lines = _cart.Select(l => new SaleLineRequest(l.ProductId, l.Quantity, l.Discount)).ToList(),
                InvoiceDiscount = _invoiceDiscount,
                CashTendered = Cash,
                CardAmount = CardAmount,
                CreditAmount = CreditAmount,
                SubmissionId = _submissionId,
            });

            _errors = result.Errors;
            if (result.IsSuccess)
            {
                var total = Totals.Total;
                var change = Change;
                await AutoPrintAsync(result.Value);
                var number = (await Sender.Send(new GetSaleQuery(result.Value))).Value?.Number ?? string.Empty;
                _done = new SaleDone(result.Value, number, total, change);
                _cart.Clear();
                ResetPayment();
                _confirmClear = false;
                await LoadStockAsync();
            }
        }
        finally
        {
            _saving = false;
        }
    }

    /// <summary>Prints the receipt right after the sale when the shop turned that on. A printer problem never undoes the sale: it shows a message and the invoice stays available.</summary>
    private async Task AutoPrintAsync(int saleId)
    {
        var settings = await BusinessSettings.GetAsync(CancellationToken.None);
        if (!settings.PrintAfterSale || settings.PrinterMode == POS.Domain.Settings.PrinterMode.Browser)
        {
            return;
        }

        var arabic = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
        var print = await Sender.Send(new POS.Application.Modules.Printing.Commands.PrintSaleReceiptCommand(saleId, arabic));
        if (!print.IsSuccess)
        {
            Toasts.Error(string.Join(" ", print.Errors.Select(e => L[e].Value)) + " " + L["Printer.UseBrowser"]);
        }
    }
}
