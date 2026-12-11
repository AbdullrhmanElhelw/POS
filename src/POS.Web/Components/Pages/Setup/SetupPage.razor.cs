using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Identity.Users.Commands.ChangeMyPassword;
using POS.Application.Modules.Settings;
using POS.Application.Modules.Settings.Commands.LoadSampleData;
using POS.Application.Modules.Settings.Commands.UpdateBusinessSettings;
using POS.Application.Modules.Settings.Queries.GetBusinessSettings;

namespace POS.Web.Components.Pages.Setup;

/// <summary>First-run checklist: business details, admin password and optional demo data.</summary>
public partial class SetupPage
{
    private BusinessSettingsDto? _settings;
    private IReadOnlyList<string> _errors = [];
    private string _name = string.Empty;
    private string? _currency;
    private string? _phone;
    private string _current = string.Empty;
    private string _new = string.Empty;
    private string _confirm = string.Empty;
    private bool _busy;
    private bool _businessDone;
    private bool _passwordDone;
    private bool _sampleDone;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override async Task InitializeAsync()
    {
        _settings = (await Sender.Send(new GetBusinessSettingsQuery())).Value;
        if (_settings is not null)
        {
            _name = _settings.BusinessName;
            _currency = _settings.CurrencySymbol;
            _phone = _settings.Phone;
        }
    }

    private Task SaveBusinessAsync() => RunAsync(async () =>
    {
        if (_settings is not { } s)
        {
            return null;
        }

        var result = await Sender.Send(new UpdateBusinessSettingsCommand(
            _name, s.TaxRatePercent, s.ReceiptFooter, _currency, s.InvoicePrefix, s.MaxDiscountPercent,
            s.AllowNegativeStock, _phone, s.Address, s.TaxNumber, s.ThermalReceipt));
        _errors = result.Errors;
        _businessDone = result.IsSuccess;
        return result.IsSuccess ? L["Settings.Saved"].Value : null;
    });

    private Task ChangePasswordAsync() => RunAsync(async () =>
    {
        if (_new != _confirm)
        {
            _errors = [L["Profile.Password.Mismatch"]];
            return null;
        }

        var result = await Sender.Send(new ChangeMyPasswordCommand(_current, _new));
        _errors = result.Errors;
        _passwordDone = result.IsSuccess;
        return result.IsSuccess ? L["Profile.Password.Changed"].Value : null;
    });

    private Task LoadSampleAsync() => RunAsync(async () =>
    {
        var result = await Sender.Send(new LoadSampleDataCommand());
        _errors = result.Errors;
        _sampleDone = result.IsSuccess;
        return result.IsSuccess ? L["Setup.SampleLoaded"].Value : null;
    });

    private async Task RunAsync(Func<Task<string?>> action)
    {
        if (_busy)
        {
            return;
        }

        _busy = true;
        try
        {
            if (await action() is { } message)
            {
                Toasts.Success(message);
            }
        }
        finally
        {
            _busy = false;
        }
    }
}
