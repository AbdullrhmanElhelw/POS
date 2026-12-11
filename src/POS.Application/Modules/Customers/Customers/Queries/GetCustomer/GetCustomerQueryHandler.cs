using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Customers;

namespace POS.Application.Modules.Customers.Customers.Queries.GetCustomer;

public sealed class GetCustomerQueryHandler(ICustomersRepository repository) : IRequestHandler<GetCustomerQuery, Result<CustomerDto>>
{
    public async Task<Result<CustomerDto>> Handle(GetCustomerQuery request, CancellationToken cancellationToken)
    {
        var customer = await repository.GetCustomerDtoAsync(request.CustomerId, cancellationToken);
        return customer is null
            ? Result<CustomerDto>.Failure(CustomerErrors.NotFound)
            : Result<CustomerDto>.Success(customer);
    }
}
