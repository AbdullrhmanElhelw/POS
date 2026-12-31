using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Cash;
using POS.Application.Modules.Cash.BusinessDay;
using POS.Application.Modules.Cash.Registers.Queries.ListRegisters;
using POS.Application.Modules.Cash.Shifts.Queries.GetMyOpenShift;
using POS.Application.Modules.Catalog.Lookups.Management;
using POS.Application.Modules.Catalog.Products;
using POS.Application.Modules.Catalog.Products.Queries.SearchProducts;
using POS.Application.Modules.Customers;
using POS.Application.Modules.Customers.Customers.Queries.SearchCustomers;
using POS.Application.Modules.Inventory.Stock.Queries.GetWarehouseStock;
using POS.Application.Modules.Inventory.Warehouses;
using POS.Application.Modules.Inventory.Warehouses.Queries.ListWarehouses;
using POS.Application.Modules.Restaurant;
using POS.Application.Modules.Sales;
using POS.Application.Modules.Sales.Sales.Commands.CreateSale;
using POS.Application.Modules.Sales.Sales.Queries.GetSale;
using POS.Domain.Sales;
using POS.Web.Components.Pages.Sales.PosComponents;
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
    private IReadOnlyList<RestaurantTableDto> _tables = [];
    private IReadOnlyList<TableSectionDto> _sections = [];
    private IReadOnlyList<DeliveryZoneDto> _zones = [];
    private IReadOnlyList<string> _errors = [];
    private CashShiftDto? _shift;
    private IReadOnlyList<CashRegisterDto> _registers = [];
    private POS.Domain.Settings.WorkMode _workMode = POS.Domain.Settings.WorkMode.Shifts;
    private bool _pricesIncludeTax;
    private bool _calcTaxAfterDiscount = true;
    private bool _calcServiceAfterDiscount = true;
    private bool _useSalesByBarcode = true;
    private DateOnly _businessDate = DateOnly.FromDateTime(DateTime.Now);
    private int _selectedRegisterId;
    private decimal _dayOpeningAmount;
    private bool _closeDayModalOpen;
    private decimal _dayCloseCounted;
    private ShiftReportDto? _closedDayReport;
    private DateOnly _closedDayDate;
    private POS.Domain.Catalog.PriceTier _activePriceTier = POS.Domain.Catalog.PriceTier.Tier1;
    private IReadOnlyDictionary<int, decimal> _stock = new Dictionary<int, decimal>();

    private string _term = string.Empty;
    private int? _categoryId;
    private int _customerId;
    private int _warehouseId;
    private OrderType _orderType = OrderType.Takeaway;
    private int _sectionId;
    private int _tableId;
    private int? _openTableOrderId;
    private int _deliveryZoneId;
    private string? _deliveryAddress;
    private decimal _invoiceDiscount;
    private decimal _cash;
    private bool _cashEdited;
    private decimal _card;
    private decimal _credit;
    private PosPayMethod _method = PosPayMethod.Cash;
    private string _currency = string.Empty;
    private POS.Application.Modules.Settings.CurrencyFormat _format = POS.Application.Modules.Settings.CurrencyFormat.Default;
    private string _businessName = string.Empty;
    private string? _logo;
    private bool _allowNegativeStock;
    private bool _loaded;
    private bool _saving;
    private bool _confirmClear;
    private bool _tableModalOpen;
    private bool _deliveryModalOpen;
    private readonly HashSet<int> _discountOpen = new();
    private Guid _submissionId = Guid.NewGuid();

    [Inject]
    private POS.Application.Modules.Settings.BusinessSettingsProvider BusinessSettings { get; set; } = default!;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private ISalesSettings Settings { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IExtendedPosService ExtendedPos { get; set; } = default!;

    [Inject]
    private POS.Application.Common.Abstractions.ICurrentUser CurrentUser { get; set; } = default!;

    [Inject]
    private POS.Web.Realtime.PosLiveSyncService LiveSync { get; set; } = default!;

    [Inject]
    private POS.Web.Configuration.ServerConnectionService TerminalConnection { get; set; } = default!;

    [Inject]
    private POS.Application.Modules.Printing.IKitchenPrinterRoutingService KitchenRouting { get; set; } = default!;

    private decimal _taxRatePercent;
    private bool _taxEnabled = true;
    private bool _serviceChargeEnabled;
    private decimal _serviceChargePercent;

    private string ActiveCashierName => CurrentUser.UserName ?? _shift?.CashierName ?? string.Empty;

    private decimal EffectiveServiceChargePercent => _orderType == OrderType.DineIn && _serviceChargeEnabled ? _serviceChargePercent : 0m;

    private DeliveryZoneDto? SelectedZone => _orderType == OrderType.Delivery
        ? _zones.FirstOrDefault(z => z.Id == _deliveryZoneId)
        : null;

    private decimal DeliveryFee => SelectedZone?.Fee ?? 0m;

    private SaleTotals Totals => SaleTotals.Calculate(
        _cart.Select(l => new PricedLine(l.Quantity, l.UnitPrice, l.Discount, l.TaxRatePercent)),
        _invoiceDiscount,
        _taxRatePercent,
        EffectiveServiceChargePercent,
        _taxEnabled,
        _pricesIncludeTax,
        _calcTaxAfterDiscount,
        _calcServiceAfterDiscount);

    private decimal GrandTotal => Totals.Total + DeliveryFee;

    private decimal CardAmount => _method switch { PosPayMethod.Card => GrandTotal, PosPayMethod.Split => _card, _ => 0 };

    private decimal CreditAmount => _method switch { PosPayMethod.Credit => GrandTotal, PosPayMethod.Split => _credit, _ => 0 };

    private decimal CashDue => GrandTotal - CardAmount - CreditAmount;

    /// <summary>Cash received. Until the cashier types an amount it follows what is still due, so a plain sale needs no typing.</summary>
    private decimal Cash
    {
        get => _method is PosPayMethod.Card or PosPayMethod.Credit ? 0 : _cashEdited ? _cash : (_cart.Count == 0 ? 0 : Math.Max(0, CashDue));
        set { _cash = value; _cashEdited = true; }
    }

    private decimal Short => _cart.Count == 0 ? 0 : Math.Max(0, CashDue - Cash);

    private decimal Change => Math.Max(0, Cash - Math.Max(0, CashDue));

    private bool NeedsCustomer => CreditAmount > 0 && _customerId == 0;

    private bool NeedsTable => _orderType == OrderType.DineIn && _tableId == 0;

    private bool CanCheckout => !_saving && _cart.Count > 0 && Short <= 0 && !NeedsCustomer && !NeedsTable;

    private bool HintIsProblem => _cart.Count == 0 || Short > 0 || NeedsCustomer || NeedsTable;

    /// <summary>One plain sentence that says what to do next (or why the big button is off).</summary>
    private string Hint =>
        _cart.Count == 0 ? L["Pos.Hint.AddItems"]
        : NeedsTable ? L["Pos.Hint.PickTable"]
        : NeedsCustomer ? L["Pos.Hint.PickCustomer"]
        : Short > 0 ? string.Format(L["Pos.Hint.Short"].Value, Num(Short))
        : Change > 0 ? $"{L["Pos.Change"]}: {Num(Change)}"
        : L["Pos.Hint.Ready"];

    private static string Initial(string? name) => string.IsNullOrEmpty(name) ? "?" : name[..1];

    private string Money(decimal amount) => _format.Format(amount);

    private string Num(decimal amount) => _format.Number(amount);

    private string StepClass(int step)
    {
        var current = _cart.Count == 0 ? 1 : 2;
        return step == current ? "pos-step pos-step-on" : step < current ? "pos-step pos-step-done" : "pos-step";
    }

    protected override async Task InitializeAsync()
    {
        var business = await Settings.GetAsync(CancellationToken.None);
        _taxEnabled = business.TaxEnabled;
        _taxRatePercent = business.EffectiveTaxRatePercent;
        _serviceChargeEnabled = business.ServiceChargeEnabled;
        _serviceChargePercent = business.ServiceChargePercent;
        _pricesIncludeTax = business.PricesIncludeTax;
        _calcTaxAfterDiscount = business.CalcTaxAfterDiscount;
        _calcServiceAfterDiscount = business.CalcServiceAfterDiscount;
        _useSalesByBarcode = business.UseSalesByBarcode;
        _workMode = business.WorkMode;
        _businessDate = business.EffectiveBusinessDate;
        _currency = business.CurrencySymbol;
        _activePriceTier = business.ActivePriceTier;
        _format = POS.Application.Modules.Settings.CurrencyFormat.From(business);
        var details = await BusinessSettings.GetAsync(CancellationToken.None);
        _businessName = details.BusinessName;
        _logo = details.LogoFileName;
        _allowNegativeStock = details.AllowNegativeStock;
        var shift = await Sender.Send(new GetMyOpenShiftQuery());
        _shift = shift.Value;
        if (_shift is not null)
        {
            await LoadPosCatalogAsync();
        }
        else if (_workMode == POS.Domain.Settings.WorkMode.DailyClose)
        {
            _registers = (await Sender.Send(new ListRegistersQuery(ActiveOnly: true))).Value ?? [];
            _selectedRegisterId = _registers.FirstOrDefault()?.Id ?? 0;
        }

        _loaded = true;
    }

    private async Task LoadPosCatalogAsync()
    {
        _warehouses = (await Sender.Send(new ListWarehousesQuery(IncludeInactive: false))).Value ?? [];
        _warehouseId = _warehouses.FirstOrDefault()?.Id ?? 0;
        _customers = (await Sender.Send(new SearchCustomersQuery { PageSize = SearchCustomersQuery.MaxPageSize })).Value?.Items ?? [];
        _categories = (await Sender.Send(new ListLookupsQuery(LookupKind.Category))).Value ?? [];
        _sections = await ExtendedPos.GetSectionsAsync(activeOnly: true);
        _sectionId = _sections.FirstOrDefault()?.Id ?? 0;
        _tables = await ExtendedPos.GetTablesAsync(activeOnly: true);
        _zones = await ExtendedPos.GetZonesAsync(activeOnly: true);
        await SearchAsync();
    }

    private async Task StartBusinessDayAsync()
    {
        if (_saving)
        {
            return;
        }

        _saving = true;
        _errors = [];
        try
        {
            var result = await Sender.Send(new StartBusinessDayCommand(
                _selectedRegisterId > 0 ? _selectedRegisterId : null,
                _dayOpeningAmount));
            _errors = result.Errors;
            if (result.IsSuccess)
            {
                _shift = (await Sender.Send(new GetMyOpenShiftQuery())).Value;
                if (_shift is not null)
                {
                    await LoadPosCatalogAsync();
                    Toasts.Success(L["BusinessDay.Started"]);
                }
            }
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task OpenCloseDayModal()
    {
        if (_shift is null)
        {
            return;
        }

        _shift = (await Sender.Send(new GetMyOpenShiftQuery())).Value ?? _shift;
        _dayCloseCounted = _shift.ExpectedAmount;
        _closeDayModalOpen = true;
    }

    private async Task CloseBusinessDayAsync()
    {
        if (_saving || _shift is null)
        {
            return;
        }

        _saving = true;
        _errors = [];
        try
        {
            var result = await Sender.Send(new CloseBusinessDayCommand(_shift.Id, _dayCloseCounted));
            _errors = result.Errors;
            if (!result.IsSuccess || result.Value is null)
            {
                return;
            }

            var closed = result.Value;
            _closeDayModalOpen = false;
            _closedDayDate = closed.ClosedBusinessDate;
            _businessDate = closed.NextBusinessDate;
            _closedDayReport = await ExtendedPos.GetShiftReportAsync(closed.ShiftId);

            var settings = await BusinessSettings.GetAsync(CancellationToken.None);
            var terminal = TerminalConnection.LoadCurrent();
            var effectiveMode = terminal.UseLocalReceiptPrinter ? terminal.ReceiptPrinterMode : settings.PrinterMode;
            var overrideMode = terminal.UseLocalReceiptPrinter ? terminal.ReceiptPrinterMode : (POS.Domain.Settings.PrinterMode?)null;
            var overrideTarget = terminal.UseLocalReceiptPrinter ? terminal.ReceiptPrinterTarget : null;
            var arabic = settings.CustomerReceiptLang == "ar";

            if (settings.PrintSummaryAfterClose && effectiveMode != POS.Domain.Settings.PrinterMode.Browser)
            {
                var printResult = await Sender.Send(new POS.Application.Modules.Printing.Commands.PrintBusinessDaySummaryCommand(
                    closed.ShiftId, closed.ClosedBusinessDate, closed.NextBusinessDate, arabic, overrideMode, overrideTarget));
                if (!printResult.IsSuccess)
                {
                    Toasts.Error(string.Join(" ", printResult.Errors.Select(e => L[e].Value)));
                }
            }
            else if (_closedDayReport is not null)
            {
                StateHasChanged();
                await Task.Delay(120);
                await Js.InvokeVoidAsync("window.print");
            }

            _shift = null;
            _cart.Clear();
            _held.Clear();
            _registers = (await Sender.Send(new ListRegistersQuery(ActiveOnly: true))).Value ?? [];
            _selectedRegisterId = _registers.FirstOrDefault()?.Id ?? 0;
            _dayOpeningAmount = 0m;
            Toasts.Success(L["BusinessDay.Closed"]);
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task OnTermChangedAsync(string term)
    {
        _term = term;
        await SearchAsync();
    }

    private async Task OnWarehouseChangedAsync(int warehouseId)
    {
        _warehouseId = warehouseId;
        await LoadStockAsync();
    }

    private async Task SearchAsync()
    {
        var result = await Sender.Send(new SearchProductsQuery { Term = _term, CategoryId = _categoryId, OnlySellable = true, PageSize = 60 });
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
        if (!_useSalesByBarcode || args.Key != "Enter" || _products.Count == 0)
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
            case "F3":
                if (_orderType == OrderType.DineIn)
                {
                    await OpenTablePickerAsync();
                }
                break;
            case "F7":
                if (_orderType == OrderType.DineIn)
                {
                    await PrintKitchenTicketAsync();
                }
                break;
            case "F9":
                await CheckoutAsync();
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
            ProductId = product.Id, Name = product.Name, Sku = product.Sku, UnitSymbol = product.UnitSymbol, UnitPrice = product.GetSellingPrice(_activePriceTier),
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

    private void SetMethod(PosPayMethod method)
    {
        _method = method;
        _cashEdited = false;
        if (method != PosPayMethod.Split)
        {
            _card = _credit = 0;
        }
    }

    private async Task ResetForNextSaleAsync()
    {
        _cart.Clear();
        _discountOpen.Clear();
        _deliveryAddress = null;
        _deliveryZoneId = 0;
        _tableId = 0;
        _sectionId = 0;
        _openTableOrderId = null;
        _customerId = 0;
        ResetPayment();
        _confirmClear = false;
        _submissionId = Guid.NewGuid();
        _term = string.Empty;
        await LoadStockAsync();
    }

    private void PayExact() => Cash = Math.Max(0, CashDue);

    private void ResetPayment()
    {
        _cash = _card = _credit = _invoiceDiscount = 0;
        _cashEdited = false;
        _method = PosPayMethod.Cash;
    }

    private async Task SetOrderType(OrderType type)
    {
        _orderType = type;
        if (type != OrderType.DineIn)
        {
            _tableId = 0;
            _openTableOrderId = null;
            _tableModalOpen = false;
        }
        else
        {
            await OpenTablePickerAsync();
        }

        if (type == OrderType.Delivery)
        {
            if (_customerId > 0)
            {
                var cust = _customers.FirstOrDefault(c => c.Id == _customerId);
                if (cust is not null)
                {
                    if (string.IsNullOrWhiteSpace(_deliveryAddress)) _deliveryAddress = cust.Address;
                    if (_deliveryZoneId == 0 && cust.DeliveryZoneId is > 0) _deliveryZoneId = cust.DeliveryZoneId.Value;
                }
            }
            else
            {
                _deliveryModalOpen = true;
            }
        }
    }

    private void OpenDeliveryModal() => _deliveryModalOpen = true;

    private void OnDeliveryCustomerConfirmed(DeliveryCustomerSelection selection)
    {
        if (selection.IsNew)
        {
            _customers = [selection.Customer, .. _customers];
        }
        else if (selection.WasUpdated)
        {
            _customers = _customers.Select(c => c.Id == selection.Customer.Id ? selection.Customer : c).ToList();
        }

        _customerId = selection.Customer.Id;
        _deliveryZoneId = selection.DeliveryZoneId;
        _deliveryAddress = selection.Address;
        _deliveryModalOpen = false;
    }

    private async Task OpenTablePickerAsync()
    {
        _sections = await ExtendedPos.GetSectionsAsync(activeOnly: true);
        _tables = await ExtendedPos.GetTablesAsync(activeOnly: true);
        if (_sectionId == 0 && _sections.Count > 0)
        {
            _sectionId = _sections[0].Id;
        }

        _tableModalOpen = true;
    }

    private void SelectModalSection(int sectionId)
    {
        _sectionId = sectionId;
    }

    private async Task SelectModalTableAsync(int tableId)
    {
        _tableModalOpen = false;
        await LoadTableAsync(tableId);
    }

    private void OnCustomerCreated(CustomerDto customer)
    {
        _customers = [customer, .. _customers];
    }

    private void OnCustomerChanged(ChangeEventArgs e)
    {
        _customerId = int.TryParse(e.Value?.ToString(), out var id) ? id : 0;
        if (_orderType == OrderType.Delivery && _customerId > 0)
        {
            var address = _customers.FirstOrDefault(c => c.Id == _customerId)?.Address;
            if (!string.IsNullOrWhiteSpace(address))
            {
                _deliveryAddress = address;
            }
        }
    }

    private async Task OnTableChangedAsync(ChangeEventArgs e)
    {
        var id = int.TryParse(e.Value?.ToString(), out var parsed) ? parsed : 0;
        await LoadTableAsync(id);
    }

    private async Task LoadTableAsync(int tableId)
    {
        _tableId = tableId;
        _openTableOrderId = null;
        if (_tableId == 0)
        {
            return;
        }

        var openOrder = await ExtendedPos.GetOpenTableOrderAsync(_tableId);
        if (openOrder is not null)
        {
            _openTableOrderId = openOrder.Id;
            _customerId = openOrder.CustomerId ?? 0;
            if (openOrder.WarehouseId > 0)
            {
                _warehouseId = openOrder.WarehouseId;
            }

            _cart.Clear();
            foreach (var item in openOrder.Items)
            {
                _cart.Add(new PosCartLine
                {
                    ProductId = item.ProductId,
                    Name = item.ProductName,
                    UnitSymbol = string.Empty,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    Discount = item.LineDiscount,
                    TaxRatePercent = item.TaxRatePercent,
                    DiscountAllowed = item.DiscountAllowed,
                    Note = item.Note,
                });
            }
        }
    }

    private async Task PrintKitchenTicketAsync()
    {
        if (_saving || _cart.Count == 0 || _tableId == 0 || _shift is null)
        {
            return;
        }

        _saving = true;
        try
        {
            var items = _cart.Select(l => new TableOrderItemInput(
                l.ProductId,
                l.Name,
                string.Empty,
                l.Quantity,
                l.UnitPrice,
                l.Discount,
                l.TaxRatePercent,
                l.DiscountAllowed,
                l.Note)).ToList();

            var orderId = await ExtendedPos.SaveAndPrintKitchenOrderAsync(
                _tableId,
                _shift.Id,
                CurrentUser.UserId ?? Guid.Empty,
                _shift.CashierName,
                _warehouseId,
                _customerId == 0 ? null : _customerId,
                items);

            _tables = await ExtendedPos.GetTablesAsync(activeOnly: true);
            await LiveSync.NotifyTablesChangedAsync();
            await PrintKitchenImmediateAsync(orderId);
            await ResetForNextSaleAsync();
            Toasts.Success(L["Pos.KitchenPrinted"]);
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task CheckoutAsync()
    {
        if (_saving || _cart.Count == 0 || Short > 0 || NeedsTable)
        {
            return;
        }

        _saving = true;
        try
        {
            var tableName = _orderType == OrderType.DineIn ? _tables.FirstOrDefault(t => t.Id == _tableId)?.Name : null;
            var zone = SelectedZone;

            var result = await Sender.Send(new CreateSaleCommand
            {
                WarehouseId = _warehouseId,
                CustomerId = _customerId == 0 ? null : _customerId,
                Lines = _cart.Select(l => new SaleLineRequest(l.ProductId, l.Quantity, l.Discount, l.Note)).ToList(),
                InvoiceDiscount = _invoiceDiscount,
                CashTendered = Cash,
                CardAmount = CardAmount,
                CreditAmount = CreditAmount,
                OrderType = _orderType,
                TableId = _orderType == OrderType.DineIn ? _tableId : null,
                TableName = tableName,
                DeliveryZoneId = zone?.Id,
                DeliveryZoneName = zone?.Name,
                DeliveryFee = DeliveryFee,
                DeliveryAddress = _orderType == OrderType.Delivery ? _deliveryAddress : null,
                SubmissionId = _submissionId,
            });

            _errors = result.Errors;
            if (result.IsSuccess)
            {
                if (_openTableOrderId is { } orderId)
                {
                    await ExtendedPos.CloseTableOrderAsync(orderId, result.Value);
                    _openTableOrderId = null;
                    _tableId = 0;
                    _tables = await ExtendedPos.GetTablesAsync(activeOnly: true);
                }

                var saleDto = (await Sender.Send(new GetSaleQuery(result.Value))).Value;
                var displayNumber = saleDto is { ReceiptSequence: > 0 } ? $"#{saleDto.ReceiptSequence}" : (saleDto?.Number ?? string.Empty);

                var completedOrderType = _orderType;
                await PrintSaleImmediateAsync(result.Value, completedOrderType);
                if (completedOrderType == OrderType.Delivery)
                {
                    await LiveSync.NotifyDeliveryChangedAsync();
                }
                else if (completedOrderType == OrderType.DineIn)
                {
                    await LiveSync.NotifyTablesChangedAsync();
                }
                await ResetForNextSaleAsync();
                Toasts.Success($"{L["Pos.Done"]} {displayNumber}");
            }
        }
        finally
        {
            _saving = false;
        }
    }

    /// <summary>Prints receipt + kitchen ticket in the background (direct printer or hidden iframe) without leaving the POS screen. For Delivery, only the kitchen prep ticket prints here; the customer receipt prints at Dispatch.</summary>
    private async Task PrintSaleImmediateAsync(int saleId, OrderType completedOrderType)
    {
        var settings = await BusinessSettings.GetAsync(CancellationToken.None);
        var terminal = TerminalConnection.LoadCurrent();
        var effectiveMode = terminal.UseLocalReceiptPrinter ? terminal.ReceiptPrinterMode : settings.PrinterMode;
        var overrideMode = terminal.UseLocalReceiptPrinter ? terminal.ReceiptPrinterMode : (POS.Domain.Settings.PrinterMode?)null;
        var overrideTarget = terminal.UseLocalReceiptPrinter ? terminal.ReceiptPrinterTarget : null;
        var arabic = settings.CustomerReceiptLang == "ar";
        var kitchenArabic = settings.KitchenReceiptLang == "ar";

        var hasCategoryPrinters = (await KitchenRouting.GetPrintersAsync()).Any(p => p.IsActive);

        if (completedOrderType == OrderType.Delivery)
        {
            if (settings.KitchenPrinterMode != POS.Domain.Settings.PrinterMode.Browser || hasCategoryPrinters)
            {
                var print = await Sender.Send(new POS.Application.Modules.Printing.Commands.PrintSaleReceiptCommand(
                    saleId, kitchenArabic, overrideMode, overrideTarget, PrintReceipt: false, PrintKitchen: true));
                if (!print.IsSuccess)
                {
                    Toasts.Error(string.Join(" ", print.Errors.Select(e => L[e].Value)));
                }
            }

            return;
        }

        var hasDirectPrinter = effectiveMode != POS.Domain.Settings.PrinterMode.Browser
            || settings.KitchenPrinterMode != POS.Domain.Settings.PrinterMode.Browser
            || hasCategoryPrinters;

        if (hasDirectPrinter)
        {
            var print = await Sender.Send(new POS.Application.Modules.Printing.Commands.PrintSaleReceiptCommand(
                saleId, arabic, overrideMode, overrideTarget));
            if (!print.IsSuccess)
            {
                Toasts.Error(string.Join(" ", print.Errors.Select(e => L[e].Value)));
            }
        }

        if (effectiveMode == POS.Domain.Settings.PrinterMode.Browser)
        {
            await Js.InvokeVoidAsync("posPrintSilent", $"sales/{saleId}?autoprint=1");
        }
    }

    /// <summary>Prints a Dine-In kitchen prep ticket in the background without opening a separate screen.</summary>
    private async Task PrintKitchenImmediateAsync(int orderId)
    {
        var settings = await BusinessSettings.GetAsync(CancellationToken.None);
        var hasCategoryPrinters = (await KitchenRouting.GetPrintersAsync()).Any(p => p.IsActive);
        var hasDirectPrinter = settings.KitchenPrinterMode != POS.Domain.Settings.PrinterMode.Browser
            || settings.PrinterMode != POS.Domain.Settings.PrinterMode.Browser
            || hasCategoryPrinters;

        if (hasDirectPrinter)
        {
            var arabic = settings.KitchenReceiptLang == "ar";
            var print = await Sender.Send(new POS.Application.Modules.Printing.Commands.PrintKitchenTicketCommand(orderId, arabic));
            if (!print.IsSuccess)
            {
                Toasts.Error(string.Join(" ", print.Errors.Select(e => L[e].Value)));
            }
        }
        else
        {
            await Js.InvokeVoidAsync("posPrintSilent", $"pos/kitchen/{orderId}?autoprint=1&delta=1");
        }
    }
}
