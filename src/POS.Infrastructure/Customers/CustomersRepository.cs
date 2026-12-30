using Microsoft.EntityFrameworkCore;
using POS.Application.Common.Paging;
using POS.Application.Modules.Customers;
using POS.Application.Modules.Customers.Customers.Queries.SearchCustomers;
using POS.Domain.Customers;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Customers;

public sealed class CustomersRepository(PosDbContext db) : ICustomersRepository
{
    public Task<Customer?> GetCustomerAsync(int id, CancellationToken cancellationToken) =>
        db.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<CustomerDto?> GetCustomerDtoAsync(int id, CancellationToken cancellationToken) =>
        ToDto(CustomerRows().Where(c => c.Id == id)).FirstOrDefaultAsync(cancellationToken);

    public async Task<PagedResult<CustomerDto>> SearchCustomersAsync(SearchCustomersQuery query, CancellationToken cancellationToken)
    {
        if (query.OwingOnly)
        {
            var owingRows = CustomerRows();
            if (!query.IncludeInactive)
            {
                owingRows = owingRows.Where(c => c.IsActive);
            }

            owingRows = owingRows.Where(c => c.Balance > 0);
            if (query.Term is not null)
            {
                owingRows = owingRows.Where(c => c.Name.Contains(query.Term)
                    || (c.Phone != null && c.Phone.Contains(query.Term))
                    || (c.Group != null && c.Group.Contains(query.Term)));
            }

            var owingCount = await owingRows.CountAsync(cancellationToken);
            var owingItems = await ToDto(owingRows
                .OrderBy(c => c.Name).ThenBy(c => c.Id)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize))
                .ToListAsync(cancellationToken);

            return new PagedResult<CustomerDto>(owingItems, owingCount, query.Page, query.PageSize);
        }

        var baseQuery = db.Customers.AsNoTracking();
        if (!query.IncludeInactive)
        {
            baseQuery = baseQuery.Where(c => c.IsActive);
        }

        if (query.Term is not null)
        {
            baseQuery = baseQuery.Where(c => c.Name.Contains(query.Term)
                || (c.Phone != null && c.Phone.Contains(query.Term))
                || (c.Group != null && c.Group.Contains(query.Term)));
        }

        var totalCount = await baseQuery.CountAsync(cancellationToken);
        var pageCustomers = await baseQuery
            .OrderBy(c => c.Name).ThenBy(c => c.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.Phone,
                c.Email,
                c.Address,
                c.Group,
                c.Notes,
                c.CreditLimit,
                c.IsActive,
                c.DeliveryZoneId
            })
            .ToListAsync(cancellationToken);

        var ids = pageCustomers.Select(c => c.Id).ToArray();
        var balances = ids.Length == 0
            ? new Dictionary<int, decimal>()
            : await db.CustomerLedgerEntries.AsNoTracking()
                .Where(e => ids.Contains(e.CustomerId))
                .GroupBy(e => e.CustomerId)
                .Select(g => new { CustomerId = g.Key, Balance = g.Sum(e => e.Amount) })
                .ToDictionaryAsync(x => x.CustomerId, x => x.Balance, cancellationToken);

        var items = pageCustomers
            .Select(c => new CustomerDto(
                c.Id,
                c.Name,
                c.Phone,
                c.Email,
                c.Address,
                c.Group,
                c.Notes,
                c.CreditLimit,
                c.IsActive,
                balances.GetValueOrDefault(c.Id, 0m),
                c.DeliveryZoneId))
            .ToList();

        return new PagedResult<CustomerDto>(items, totalCount, query.Page, query.PageSize);
    }

    public async Task<decimal> GetBalanceAsync(int customerId, CancellationToken cancellationToken) =>
        await db.CustomerLedgerEntries.Where(e => e.CustomerId == customerId).SumAsync(e => (decimal?)e.Amount, cancellationToken) ?? 0m;

    public async Task<PagedResult<LedgerEntryDto>> GetLedgerAsync(int customerId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var entries = db.CustomerLedgerEntries.AsNoTracking().Where(e => e.CustomerId == customerId);
        var totalCount = await entries.CountAsync(cancellationToken);
        var items = await entries
            .OrderByDescending(e => e.CreatedAtUtc).ThenByDescending(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new LedgerEntryDto(e.Id, e.Type, e.Amount, e.Reference, e.Note, e.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return new PagedResult<LedgerEntryDto>(items, totalCount, page, pageSize);
    }

    public void AddCustomer(Customer customer) => db.Customers.Add(customer);

    public void AddLedgerEntry(CustomerLedgerEntry entry) => db.CustomerLedgerEntries.Add(entry);

    public async Task<bool> IsCustomerInUseAsync(int customerId, CancellationToken cancellationToken) =>
        await db.Sales.AnyAsync(s => s.CustomerId == customerId, cancellationToken)
        || await db.CustomerLedgerEntries.AnyAsync(e => e.CustomerId == customerId, cancellationToken)
        || await db.TableOrders.AnyAsync(t => t.CustomerId == customerId, cancellationToken);

    public void RemoveCustomer(Customer customer) => db.Customers.Remove(customer);

    private static IQueryable<CustomerDto> ToDto(IQueryable<CustomerRow> rows) =>
        rows.Select(c => new CustomerDto(
            c.Id, c.Name, c.Phone, c.Email, c.Address, c.Group, c.Notes, c.CreditLimit, c.IsActive, c.Balance, c.DeliveryZoneId));

    private IQueryable<CustomerRow> CustomerRows() =>
        db.Customers.AsNoTracking().Select(c => new CustomerRow
        {
            Id = c.Id,
            Name = c.Name,
            Phone = c.Phone,
            Email = c.Email,
            Address = c.Address,
            Group = c.Group,
            Notes = c.Notes,
            CreditLimit = c.CreditLimit,
            DeliveryZoneId = c.DeliveryZoneId,
            IsActive = c.IsActive,
            Balance = db.CustomerLedgerEntries.Where(e => e.CustomerId == c.Id).Sum(e => (decimal?)e.Amount) ?? 0m,
        });
}
