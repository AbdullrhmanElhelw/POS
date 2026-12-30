using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using POS.Application.Common.Messaging;
using POS.Application.Modules.Printing.Commands;
using POS.Application.Modules.Restaurant;
using POS.Application.Modules.Settings;
using POS.Domain.Common;
using POS.Domain.Settings;
using POS.Web.Configuration;

namespace POS.Web.Components.Pages.Delivery;

public partial class DeliveryDispatchPage : IAsyncDisposable
{
    [Inject] private IExtendedPosService ExtendedPos { get; set; } = default!;
    [Inject] private BusinessSettingsProvider BusinessSettings { get; set; } = default!;
    [Inject] private ServerConnectionService TerminalConnection { get; set; } = default!;
    [Inject] private IJSRuntime Js { get; set; } = default!;
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;
    [Inject] private POS.Web.Realtime.PosLiveSyncService LiveSync { get; set; } = default!;

    private IReadOnlyList<DispatchOrderDto>? _orders;
    private IReadOnlyList<DeliveryDriverDto> _drivers = [];
    private IReadOnlyList<string> _errors = [];
    private readonly HashSet<int> _selectedIds = [];
    private DispatchManifestDto? _manifest;
    private DateOnly _date = DateOnly.FromDateTime(DateTime.Today);
    private bool _pendingOnly = true;
    private string _searchTerm = string.Empty;
    private int _driverId;
    private bool _busy;
    private int _knownUnassignedCount;
    private bool _hasOpenShift;

    private CancellationTokenSource? _pollCts;

    private int PendingCount => _orders?.Count(o => o.DriverId is null) ?? 0;
    private int AssignedCount => _orders?.Count(o => o.DriverId is not null) ?? 0;

    private IReadOnlyList<DispatchOrderDto>? FilteredOrders
    {
        get
        {
            if (_orders is null) return null;
            if (string.IsNullOrWhiteSpace(_searchTerm)) return _orders;
            var q = _searchTerm.Trim();
            return _orders.Where(o =>
                (o.CustomerName?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false)
                || (o.CustomerPhone?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false)
                || o.ReceiptSequence.ToString().Contains(q, StringComparison.Ordinal)
                || o.SaleId.ToString().Contains(q, StringComparison.Ordinal)).ToList();
        }
    }

    private decimal SelectedCashTotal => _orders?
        .Where(o => _selectedIds.Contains(o.SaleId))
        .Sum(o => o.Total) ?? 0m;

    private decimal SelectedFeesTotal => _orders?
        .Where(o => _selectedIds.Contains(o.SaleId))
        .Sum(o => o.DeliveryFee) ?? 0m;

    protected override async Task InitializeAsync()
    {
        _drivers = await ExtendedPos.GetDriversAsync(activeOnly: true);
        await LoadAsync();
        _knownUnassignedCount = _orders?.Count(o => o.DriverId is null) ?? 0;
        LiveSync.DeliveryChanged += OnLiveDeliveryChangedAsync;
        StartPolling();
    }

    private Task OnLiveDeliveryChangedAsync() => InvokeAsync(async () =>
    {
        await RefreshWithChimeAsync();
        StateHasChanged();
    });

    private async Task RefreshWithChimeAsync()
    {
        await LoadAsync();
        var currentUnassigned = _orders?.Count(o => o.DriverId is null) ?? 0;
        if (currentUnassigned > _knownUnassignedCount)
        {
            await Js.InvokeVoidAsync("posPlayChime");
        }
        _knownUnassignedCount = currentUnassigned;
    }

    private void StartPolling()
    {
        _pollCts?.Cancel();
        _pollCts?.Dispose();
        _pollCts = new CancellationTokenSource();
        var token = _pollCts.Token;

        _ = Task.Run(async () =>
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
            try
            {
                while (await timer.WaitForNextTickAsync(token))
                {
                    if (_busy) continue;
                    await InvokeAsync(async () =>
                    {
                        await LoadAsync();
                        StateHasChanged();
                    });
                }
            }
            catch (OperationCanceledException)
            {
            }
        }, token);
    }

    private async Task LoadAsync()
    {
        _orders = await ExtendedPos.GetDeliveryOrdersAsync(_date, _pendingOnly);
        _drivers = await ExtendedPos.GetDriversAsync(activeOnly: true);
        _hasOpenShift = (await Sender.Send(new POS.Application.Modules.Cash.Shifts.Queries.GetMyOpenShift.GetMyOpenShiftQuery())).IsSuccess;
    }

    private async Task OnDateChangedAsync(DateOnly date)
    {
        _date = date;
        await LoadAsync();
    }

    private async Task OnPendingOnlyChangedAsync(bool pendingOnly)
    {
        _pendingOnly = pendingOnly;
        await LoadAsync();
    }

    private void ToggleOrder(int saleId)
    {
        if (!_selectedIds.Add(saleId))
        {
            _selectedIds.Remove(saleId);
        }
    }

    private async Task DispatchAsync()
    {
        _busy = true;
        _errors = [];
        try
        {
            var assignedIds = _selectedIds.ToList();
            _manifest = await ExtendedPos.AssignDriverAsync(_driverId, assignedIds);
            _selectedIds.Clear();
            _driverId = 0;
            await LoadAsync();
            await LiveSync.NotifyDeliveryChangedAsync();
            StateHasChanged();

            var settings = await BusinessSettings.GetAsync(CancellationToken.None);
            var terminal = TerminalConnection.LoadCurrent();
            var effectiveMode = terminal.UseLocalReceiptPrinter ? terminal.ReceiptPrinterMode : settings.PrinterMode;
            var overrideMode = terminal.UseLocalReceiptPrinter ? terminal.ReceiptPrinterMode : (PrinterMode?)null;
            var overrideTarget = terminal.UseLocalReceiptPrinter ? terminal.ReceiptPrinterTarget : null;

            if (effectiveMode != PrinterMode.Browser)
            {
                var arabic = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
                foreach (var saleId in assignedIds)
                {
                    await Sender.Send(new PrintSaleReceiptCommand(
                        saleId, arabic, overrideMode, overrideTarget, PrintReceipt: true, PrintKitchen: false));
                }
            }
            else
            {
                await Task.Delay(120);
                await Js.InvokeVoidAsync("window.print");
            }
        }
        catch (DomainException ex)
        {
            _errors = [L[ex.Message].Value];
        }
        finally
        {
            _busy = false;
        }
    }

    private async Task PrintAsync() => await Js.InvokeVoidAsync("window.print");

    private async Task CompleteOrderAsync(int saleId)
    {
        _busy = true;
        try
        {
            await ExtendedPos.CompleteDeliveryAsync(saleId);
            await LoadAsync();
            await LiveSync.NotifyDeliveryChangedAsync();
        }
        finally
        {
            _busy = false;
        }
    }

    private async Task CompleteDriverAsync(int driverId)
    {
        _busy = true;
        try
        {
            await ExtendedPos.CompleteDriverDeliveriesAsync(driverId);
            if (_driverId == driverId) _driverId = 0;
            await LoadAsync();
            await LiveSync.NotifyDeliveryChangedAsync();
        }
        finally
        {
            _busy = false;
        }
    }

    public ValueTask DisposeAsync()
    {
        LiveSync.DeliveryChanged -= OnLiveDeliveryChangedAsync;
        _pollCts?.Cancel();
        _pollCts?.Dispose();
        return ValueTask.CompletedTask;
    }
}
