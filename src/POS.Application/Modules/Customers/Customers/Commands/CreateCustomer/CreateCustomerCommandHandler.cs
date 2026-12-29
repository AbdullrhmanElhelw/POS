using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Customers;

namespace POS.Application.Modules.Customers.Customers.Commands.CreateCustomer;

public sealed class CreateCustomerCommandHandler(ICustomersRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCustomerCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = Customer.Create(
            request.Name, request.Phone, request.Email, request.Address, request.Group, request.Notes, request.CreditLimit, request.DeliveryZoneId);
        repository.AddCustomer(customer);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(customer.Id);
    }
}
