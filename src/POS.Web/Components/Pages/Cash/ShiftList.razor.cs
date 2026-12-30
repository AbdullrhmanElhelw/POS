using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Paging;
using POS.Application.Modules.Cash;
using POS.Application.Modules.Cash.Registers.Queries.ListRegisters;
using POS.Application.Modules.Cash.Shifts.Queries.SearchShifts;
using POS.Domain.Cash;

namespace POS.Web.Components.Pages.Cash;

public partial class ShiftList
{
    private PagedResult<CashShiftDto>? _page;
    private IReadOnlyList<CashRegisterDto> _registers = [];
    private IReadOnlyList<string> _errors = [];
    private bool _isDailyMode;

    private int _registerId;
    private string? _status;
    private int _pageNumber = 1;
    private int _pageSize = 20;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private POS.Application.Modules.Sales.ISalesSettings SalesSettings { get; set; } = default!;

    protected override async Task InitializeAsync()
    {
        _isDailyMode = (await SalesSettings.GetAsync(CancellationToken.None)).WorkMode == POS.Domain.Settings.WorkMode.DailyClose;
        _registers = (await Sender.Send(new ListRegistersQuery())).Value ?? [];
        await LoadAsync();
    }

    private static string DifferenceClass(decimal? difference) => difference switch
    {
        < 0 => "font-semibold text-red-700",
        > 0 => "font-semibold text-amber-700",
        _ => string.Empty,
    };

    private async Task SearchAsync()
    {
        _pageNumber = 1;
        await LoadAsync();
    }

    private async Task GoToPageAsync(int page)
    {
        _pageNumber = page;
        await LoadAsync();
    }

    private async Task ChangePageSizeAsync(int pageSize)
    {
        _pageSize = pageSize;
        _pageNumber = 1;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var result = await Sender.Send(new SearchShiftsQuery
        {
            RegisterId = _registerId == 0 ? null : _registerId,
            Status = Enum.TryParse<CashShiftStatus>(_status, out var status) ? status : null,
            Page = _pageNumber,
            PageSize = _pageSize,
        });

        _errors = result.Errors;
        _page = result.Value;
    }
}
