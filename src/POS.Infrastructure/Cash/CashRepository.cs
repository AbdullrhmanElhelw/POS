using Microsoft.EntityFrameworkCore;
using POS.Application.Common.Paging;
using POS.Application.Modules.Cash;
using POS.Application.Modules.Cash.Shifts.Queries.SearchShifts;
using POS.Domain.Cash;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Cash;

public sealed class CashRepository(PosDbContext db) : ICashRepository
{
    public Task<CashRegister?> GetRegisterAsync(int id, CancellationToken cancellationToken) =>
        db.CashRegisters.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public Task<bool> RegisterNameExistsAsync(string name, int? excludedId, CancellationToken cancellationToken) =>
        db.CashRegisters.AnyAsync(r => r.Name == name && r.Id != excludedId, cancellationToken);

    public async Task<IReadOnlyList<CashRegisterDto>> ListRegistersAsync(bool activeOnly, CancellationToken cancellationToken)
    {
        var registers = db.CashRegisters.AsNoTracking();
        if (activeOnly)
        {
            registers = registers.Where(r => r.IsActive);
        }

        return await ToDto(registers.OrderBy(r => r.Name)).ToListAsync(cancellationToken);
    }

    public Task<CashRegisterDto?> GetRegisterDtoAsync(int id, CancellationToken cancellationToken) =>
        ToDto(db.CashRegisters.AsNoTracking().Where(r => r.Id == id)).FirstOrDefaultAsync(cancellationToken);

    public Task<CashShift?> GetShiftAsync(int id, CancellationToken cancellationToken) =>
        db.CashShifts.Include(s => s.Movements).FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task<CashShiftDto?> GetShiftDtoAsync(int id, CancellationToken cancellationToken)
    {
        var shift = await ToDto(ShiftRows().Where(s => s.Id == id)).FirstOrDefaultAsync(cancellationToken);
        if (shift is null)
        {
            return null;
        }

        var movements = await db.CashMovements.AsNoTracking()
            .Where(m => EF.Property<int>(m, "CashShiftId") == id)
            .OrderByDescending(m => m.CreatedAtUtc).ThenByDescending(m => m.Id)
            .Select(m => new CashMovementDto(m.Id, m.Type, m.Amount, m.Reference, m.Note, m.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return shift with { Movements = movements };
    }

    public async Task<PagedResult<CashShiftDto>> SearchShiftsAsync(SearchShiftsQuery query, CancellationToken cancellationToken)
    {
        var rows = ShiftRows();

        if (query.RegisterId is { } registerId)
        {
            rows = rows.Where(s => s.RegisterId == registerId);
        }

        if (query.Status is { } status)
        {
            rows = rows.Where(s => s.Status == status);
        }

        var totalCount = await rows.CountAsync(cancellationToken);
        var items = await ToDto(rows
            .OrderByDescending(s => s.OpenedAtUtc).ThenByDescending(s => s.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize))
            .ToListAsync(cancellationToken);

        return new PagedResult<CashShiftDto>(items, totalCount, query.Page, query.PageSize);
    }

    public Task<bool> HasOpenShiftOnRegisterAsync(int registerId, CancellationToken cancellationToken) =>
        db.CashShifts.AnyAsync(s => s.RegisterId == registerId && s.Status == CashShiftStatus.Open, cancellationToken);

    public Task<int?> GetOpenShiftIdForUserAsync(Guid userId, CancellationToken cancellationToken) =>
        db.CashShifts.AsNoTracking()
            .Where(s => s.CashierUserId == userId && s.Status == CashShiftStatus.Open)
            .Select(s => (int?)s.Id)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<int?> GetAnyOpenShiftIdAsync(CancellationToken cancellationToken) =>
        db.CashShifts.AsNoTracking()
            .Where(s => s.Status == CashShiftStatus.Open)
            .OrderByDescending(s => s.CreatedAtUtc)
            .ThenByDescending(s => s.Id)
            .Select(s => (int?)s.Id)
            .FirstOrDefaultAsync(cancellationToken);

    public void AddRegister(CashRegister register) => db.CashRegisters.Add(register);

    public void AddShift(CashShift shift) => db.CashShifts.Add(shift);

    private static IQueryable<CashShiftDto> ToDto(IQueryable<ShiftRow> rows) =>
        rows.Select(s => new CashShiftDto(
            s.Id, s.RegisterId, s.RegisterName, s.CashierName, s.OpenedAtUtc, s.OpeningAmount, s.Status, s.ClosedAtUtc,
            s.ExpectedAmount, s.CountedAmount, s.ReviewedAtUtc, Array.Empty<CashMovementDto>(), s.BusinessDate));

    private IQueryable<CashRegisterDto> ToDto(IQueryable<CashRegister> registers) =>
        registers.Select(r => new CashRegisterDto(
            r.Id,
            r.Name,
            r.IsActive,
            db.CashShifts.Where(s => s.RegisterId == r.Id && s.Status == CashShiftStatus.Open).Select(s => (int?)s.Id).FirstOrDefault()));

    private IQueryable<ShiftRow> ShiftRows() =>
        from s in db.CashShifts.AsNoTracking()
        join r in db.CashRegisters.AsNoTracking() on s.RegisterId equals r.Id
        select new ShiftRow
        {
            Id = s.Id,
            RegisterId = r.Id,
            RegisterName = r.Name,
            CashierName = s.CashierName,
            OpenedAtUtc = s.CreatedAtUtc,
            OpeningAmount = s.OpeningAmount,
            Status = s.Status,
            ClosedAtUtc = s.ClosedAtUtc,
            ExpectedAmount = s.OpeningAmount + (s.Movements.Sum(m => (decimal?)m.Amount) ?? 0m),
            CountedAmount = s.CountedAmount,
            ReviewedAtUtc = s.ReviewedAtUtc,
            BusinessDate = s.BusinessDate,
        };
}
