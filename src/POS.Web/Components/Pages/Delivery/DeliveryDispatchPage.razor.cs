using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using POS.Application.Modules.Restaurant;
using POS.Domain.Common;

namespace POS.Web.Components.Pages.Delivery;

public partial class DeliveryDispatchPage : IAsyncDisposable
{
    [Inject] private IExtendedPosService ExtendedPos { get; set; } = default!;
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
    private int _driverId;
    private bool _busy;

    private CancellationTokenSource? _pollCts;

    private decimal SelectedCashTotal => _orders?
        .Where(o => _selectedIds.Contains(o.SaleId))
        .Sum(o => o.Total) ?? 0m;

    private int _knownUnassignedCount;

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

    private async Task LoadAsync() => _orders = await ExtendedPos.GetDeliveryOrdersAsync(_date, _pendingOnly);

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
            _manifest = await ExtendedPos.AssignDriverAsync(_driverId, _selectedIds.ToList());
            _selectedIds.Clear();
            await LoadAsync();
            await Js.InvokeVoidAsync("window.print");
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

    public ValueTask DisposeAsync()
    {
        LiveSync.DeliveryChanged -= OnLiveDeliveryChangedAsync;
        _pollCts?.Cancel();
        _pollCts?.Dispose();
        return ValueTask.CompletedTask;
    }
}
