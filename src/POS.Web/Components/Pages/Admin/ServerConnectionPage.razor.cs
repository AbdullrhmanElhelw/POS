using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Localization;
using POS.Domain.Identity;
using POS.Web.Configuration;

namespace POS.Web.Components.Pages.Admin;

public partial class ServerConnectionPage
{
    [Inject] private ServerConnectionService ConnectionService { get; set; } = default!;
    [Inject] private ServerStartupState StartupState { get; set; } = default!;
    [Inject] private AuthenticationStateProvider AuthStateProvider { get; set; } = default!;
    [Inject] private IAuthorizationService AuthorizationService { get; set; } = default!;
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private ServerConnectionOptions _options = new();
    private bool _allowed = true;
    private bool _busy;
    private bool _statusOk;
    private string? _statusMessage;

    protected override async Task InitializeAsync()
    {
        if (!StartupState.DatabaseStartupFailed)
        {
            var auth = await AuthStateProvider.GetAuthenticationStateAsync();
            var check = await AuthorizationService.AuthorizeAsync(auth.User, Permissions.SystemServerConnection);
            _allowed = check.Succeeded;
        }

        _options = ConnectionService.LoadCurrent();
    }

    private void OnModeChanged(TerminalMode mode)
    {
        _options.Mode = mode;
        if (mode == TerminalMode.Server && (string.IsNullOrWhiteSpace(_options.ServerAddress) || _options.ServerAddress.Contains(',')))
        {
            _options.ServerAddress = @".\SQLEXPRESS";
            _options.UseWindowsAuth = true;
        }
        else if (mode == TerminalMode.Client)
        {
            if (_options.ServerAddress.StartsWith('.') || _options.ServerAddress.Equals("localhost", StringComparison.OrdinalIgnoreCase))
            {
                _options.ServerAddress = "192.168.1.10,1433";
            }
            _options.UseWindowsAuth = false;
        }
    }

    private async Task TestAsync()
    {
        _busy = true;
        _statusMessage = null;
        try
        {
            var (ok, err) = await ConnectionService.TestConnectionAsync(_options);
            _statusOk = ok;
            _statusMessage = ok
                ? L["Server.TestSuccess"].Value
                : $"{L["Server.TestFailed"].Value}: {err}";
        }
        finally
        {
            _busy = false;
        }
    }

    private async Task SaveAsync()
    {
        _busy = true;
        _statusMessage = null;
        try
        {
            await ConnectionService.SaveAsync(_options);
            _statusOk = true;
            _statusMessage = L["Server.SavedRestart"].Value;
            Toasts.Success(_statusMessage);
        }
        finally
        {
            _busy = false;
        }
    }
}
