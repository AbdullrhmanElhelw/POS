using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Customers.Customers.Queries.GetCustomer;

public sealed record GetCustomerQuery(int CustomerId) : IQuery<CustomerDto>, IRequirePermission
{
    public string Permission => Permissions.CustomersView;
}
