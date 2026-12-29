using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Customers;

namespace POS.Application.Modules.Customers.Customers.Commands.UpdateCustomer;

public sealed class UpdateCustomerCommandHandler(ICustomersRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCustomerCommand, Result>
{
    public async Task<Result> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await repository.GetCustomerAsync(request.Id, cancellationToken);
        if (customer is null)
        {
            return Result.Failure(CustomerErrors.NotFound);
        }

        customer.UpdateDetails(
            request.Name, request.Phone, request.Email, request.Address, request.Group, request.Notes, request.CreditLimit, request.DeliveryZoneId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
