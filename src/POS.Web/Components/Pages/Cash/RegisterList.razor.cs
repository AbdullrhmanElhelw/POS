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

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override Task InitializeAsync() => LoadAsync();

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
