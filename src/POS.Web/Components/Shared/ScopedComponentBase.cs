using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using POS.Application.Common.Messaging;
using POS.Web.Security;

namespace POS.Web.Components.Shared;

/// <summary>
/// A component with its own DI scope (one DbContext per component, as Blazor Server requires)
/// that also carries the signed-in user into that scope so services can check permissions.
/// </summary>
public abstract class ScopedComponentBase : OwningComponentBase<ISender>
{
    /// <summary>Runs commands and queries inside this component's own scope.</summary>
    protected ISender Sender => Service;

    /// <summary>Short success and error messages shown at the corner of the screen. Shared by the whole browser tab.</summary>
    [Inject]
    protected ToastService Toasts { get; set; } = default!;

    /// <summary>The business currency format (symbol, position, decimals), loaded before the page's own load runs.</summary>
    protected POS.Application.Modules.Settings.CurrencyFormat Currency { get; private set; } = POS.Application.Modules.Settings.CurrencyFormat.Default;

    /// <summary>Writes an amount in the business currency, or a dash when there is none.</summary>
    protected string Money(decimal? amount) => amount is null ? "-" : Currency.Format(amount.Value);

    [CascadingParameter]
    private Task<AuthenticationState>? AuthenticationState { get; set; }

    private bool _disposed;
    private CancellationTokenSource? _debounce;
    private readonly CancellationTokenSource _lifetime = new();
    private readonly CancellationToken _lifetimeToken;

    protected ScopedComponentBase() => _lifetimeToken = _lifetime.Token;

    /// <summary>Cancels initialization queries when the user leaves this page.</summary>
    protected CancellationToken LifetimeToken => _lifetimeToken;

    /// <summary>Runs <paramref name="action"/> once the user stops typing for a moment (used by live search boxes).</summary>
    protected async Task Debounce(Func<Task> action, int delayMilliseconds = 350)
    {
        _debounce?.Cancel();
        var source = _debounce = new CancellationTokenSource();
        try
        {
            await Task.Delay(delayMilliseconds, source.Token);
        }
        catch (TaskCanceledException)
        {
            return;
        }

        await action();
    }

    protected sealed override async Task OnInitializedAsync()
    {
        try
        {
            if (AuthenticationState is not null)
            {
                var state = await AuthenticationState;
                ScopedServices.GetRequiredService<ScopedUserAccessor>().User = state.User;
            }

            var settings = await ScopedServices.GetRequiredService<POS.Application.Modules.Settings.BusinessSettingsProvider>().GetAsync(LifetimeToken);
            Currency = POS.Application.Modules.Settings.CurrencyFormat.From(settings);
            await InitializeAsync();
        }
        catch (OperationCanceledException) when (_disposed)
        {
            // Initialization is read-only and can be abandoned when the user leaves the page.
        }
        catch (ObjectDisposedException) when (_disposed)
        {
            // The user navigated away (or the tab closed) while the first load was still running. The component
            // and its DbContext are already gone, so there is nothing left to show and nothing to report.
        }
    }

    protected sealed override async Task OnParametersSetAsync()
    {
        try
        {
            await ParametersChangedAsync();
        }
        catch (OperationCanceledException) when (_disposed)
        {
            // The component was removed while its parameter-dependent read was in flight.
        }
        catch (ObjectDisposedException) when (_disposed)
        {
            // Same as the first load: the user already left the page.
        }
    }

    /// <summary>Runs when the route parameters change (for example the id in the address). Replaces OnParametersSetAsync.</summary>
    protected virtual Task ParametersChangedAsync() => Task.CompletedTask;

    protected override void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _lifetime.Cancel();
        _lifetime.Dispose();
        _debounce?.Cancel();
        _debounce?.Dispose();
        base.Dispose(disposing);
    }

    protected virtual Task InitializeAsync() => Task.CompletedTask;
}
