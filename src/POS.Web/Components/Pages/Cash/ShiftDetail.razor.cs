using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Cash;
using POS.Application.Modules.Cash.Shifts.Commands.CloseShift;
using POS.Application.Modules.Cash.Shifts.Commands.ReviewShift;
using POS.Application.Modules.Cash.Shifts.Queries.GetShift;
using POS.Domain.Cash;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Cash;

public partial class ShiftDetail
{
    private readonly CashMovementFormModel _movement = new();
    private readonly CloseShiftFormModel _close = new();
    private CashShiftDto? _shift;
    private IReadOnlyList<string> _errors = [];
    private bool _notFound;
    private bool _busy;
    private bool _isDailyMode;

    [Parameter]
    public int Id { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private POS.Application.Modules.Sales.ISalesSettings SalesSettings { get; set; } = default!;

    private string DifferenceClass => _shift?.Difference switch
    {
        < 0 => "text-red-700",
        > 0 => "text-amber-700",
        _ => "text-slate-900",
    };

    protected override Task ParametersChangedAsync() => LoadAsync();

    private Task RecordMovementAsync() => RunAsync(async () =>
    {
        var result = await Sender.Send(_movement.ToCommand(Id));
        if (result.IsSuccess)
        {
            _movement.Amount = 0;
            _movement.Note = null;
        }

        return result.Errors;
    });

    private Task CloseAsync() => RunAsync(async () => (await Sender.Send(new CloseShiftCommand(Id, _close.CountedAmount))).Errors);

    private Task ReviewAsync() => RunAsync(async () => (await Sender.Send(new ReviewShiftCommand(Id))).Errors);

    private async Task RunAsync(Func<Task<IReadOnlyList<string>>> action)
    {
        if (_busy)
        {
            return;
        }

        _busy = true;
        try
        {
            var errors = await action();
            await LoadAsync();
            _errors = errors;
        }
        finally
        {
            _busy = false;
        }
    }

    private async Task LoadAsync()
    {
        _isDailyMode = (await SalesSettings.GetAsync(CancellationToken.None)).WorkMode == POS.Domain.Settings.WorkMode.DailyClose;
        var shift = await Sender.Send(new GetShiftQuery(Id));
        _notFound = !shift.IsSuccess;
        _shift = shift.Value;
        _errors = [];
    }
}
