using POS.Application.Common.Paging;
using POS.Application.Modules.Cash.Shifts.Queries.SearchShifts;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash;

/// <summary>Persistence contract owned by the Cash module and implemented by Infrastructure.</summary>
public interface ICashRepository
{
    Task<CashRegister?> GetRegisterAsync(int id, CancellationToken cancellationToken);

    Task<bool> RegisterNameExistsAsync(string name, int? excludedId, CancellationToken cancellationToken);

    Task<IReadOnlyList<CashRegisterDto>> ListRegistersAsync(bool activeOnly, CancellationToken cancellationToken);

    Task<CashRegisterDto?> GetRegisterDtoAsync(int id, CancellationToken cancellationToken);

    Task<CashShift?> GetShiftAsync(int id, CancellationToken cancellationToken);

    Task<CashShiftDto?> GetShiftDtoAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<CashShiftDto>> SearchShiftsAsync(SearchShiftsQuery query, CancellationToken cancellationToken);

    Task<bool> HasOpenShiftOnRegisterAsync(int registerId, CancellationToken cancellationToken);

    /// <summary>The id of the open shift of this cashier, if any.</summary>
    Task<int?> GetOpenShiftIdForUserAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>The id of the active shared business-day shift (any open shift), if any.</summary>
    Task<int?> GetAnyOpenShiftIdAsync(CancellationToken cancellationToken);

    /// <summary>Resolves the active open shift according to the selected <paramref name="workMode"/>.</summary>
    Task<int?> ResolveActiveShiftIdAsync(Guid userId, POS.Domain.Settings.WorkMode workMode, CancellationToken cancellationToken) =>
        workMode == POS.Domain.Settings.WorkMode.DailyClose
            ? GetAnyOpenShiftIdAsync(cancellationToken)
            : GetOpenShiftIdForUserAsync(userId, cancellationToken);

    void AddRegister(CashRegister register);

    void AddShift(CashShift shift);
}
