using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Cash;
using POS.Application.Modules.Cash.Registers.Commands.SetRegisterActive;
using POS.Application.Modules.Cash.Registers.Queries.ListRegisters;

namespace POS.Web.Components.Pages.Cash;

public partial class RegisterList
{
    private IReadOnlyList<CashRegisterDto>? _registers;
    private IReadOnlyList<string> _errors = [];
    private bool _isDailyMode;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private POS.Application.Modules.Sales.ISalesSettings SalesSettings { get; set; } = default!;

    protected override async Task InitializeAsync()
    {
        _isDailyMode = (await SalesSettings.GetAsync(CancellationToken.None)).WorkMode == POS.Domain.Settings.WorkMode.DailyClose;
        await LoadAsync();
    }

    private CashRegisterDto? _toggleTarget;

    private void AskToggle(CashRegisterDto item) => _toggleTarget = item;

    private void CancelToggle() => _toggleTarget = null;

    private async Task ConfirmToggleAsync()
    {
        var target = _toggleTarget;
        _toggleTarget = null;
        if (target is not null)
        {
            await ToggleActiveAsync(target);
        }
    }

    private async Task ToggleActiveAsync(CashRegisterDto register)
    {
        var result = await Sender.Send(new SetRegisterActiveCommand(register.Id, !register.IsActive));
        _errors = result.Errors;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var result = await Sender.Send(new ListRegistersQuery());
        _errors = _errors.Count > 0 ? _errors : result.Errors;
        _registers = result.Value;
    }
}
