using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Cash;
using POS.Application.Modules.Cash.Registers.Queries.ListRegisters;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Cash;

public partial class ShiftOpen
{
    private readonly OpenShiftFormModel _model = new();
    private IReadOnlyList<CashRegisterDto>? _registers;
    private IReadOnlyList<string> _errors = [];
    private bool _saving;
    private bool _isDailyMode;

    [SupplyParameterFromQuery]
    public int? RegisterId { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private POS.Application.Modules.Sales.ISalesSettings SalesSettings { get; set; } = default!;

    protected override async Task ParametersChangedAsync()
    {
        _isDailyMode = (await SalesSettings.GetAsync(CancellationToken.None)).WorkMode == POS.Domain.Settings.WorkMode.DailyClose;
        var result = await Sender.Send(new ListRegistersQuery(ActiveOnly: true));
        _registers = (result.Value ?? []).Where(r => r.OpenShiftId is null).ToList();
        _errors = result.Errors;
        if (_model.RegisterId == 0 && RegisterId is { } id && _registers.Any(r => r.Id == id))
        {
            _model.RegisterId = id;
        }
    }

    private async Task SaveAsync()
    {
        if (_saving)
        {
            return;
        }

        _saving = true;
        try
        {
            var result = await Sender.Send(_model.ToCommand());
            _errors = result.Errors;
            if (result.IsSuccess)
            {
                Toasts.Success(L["Common.Saved"]);
                Navigation.NavigateTo($"cash/shifts/{result.Value}");
            }
        }
        finally
        {
            _saving = false;
        }
    }
}
