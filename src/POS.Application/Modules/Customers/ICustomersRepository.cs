using POS.Application.Common.Paging;
using POS.Application.Modules.Customers.Customers.Queries.SearchCustomers;
using POS.Domain.Customers;

namespace POS.Application.Modules.Customers;

/// <summary>Persistence contract owned by the Customers module and implemented by Infrastructure.</summary>
public interface ICustomersRepository
{
    Task<Customer?> GetCustomerAsync(int id, CancellationToken cancellationToken);

    Task<CustomerDto?> GetCustomerDtoAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<CustomerDto>> SearchCustomersAsync(SearchCustomersQuery query, CancellationToken cancellationToken);

    /// <summary>Credit sales minus payments for one customer.</summary>
    Task<decimal> GetBalanceAsync(int customerId, CancellationToken cancellationToken);

    Task<PagedResult<LedgerEntryDto>> GetLedgerAsync(int customerId, int page, int pageSize, CancellationToken cancellationToken);

    void AddCustomer(Customer customer);

    void AddLedgerEntry(CustomerLedgerEntry entry);

    Task<bool> IsCustomerInUseAsync(int customerId, CancellationToken cancellationToken);

    void RemoveCustomer(Customer customer);
}
