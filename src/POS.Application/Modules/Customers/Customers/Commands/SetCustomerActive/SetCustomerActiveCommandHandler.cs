using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Customers;

namespace POS.Application.Modules.Customers.Customers.Commands.SetCustomerActive;

public sealed class SetCustomerActiveCommandHandler(ICustomersRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<SetCustomerActiveCommand, Result>
{
    public async Task<Result> Handle(SetCustomerActiveCommand request, CancellationToken cancellationToken)
    {
        var customer = await repository.GetCustomerAsync(request.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure(CustomerErrors.NotFound);
        }

        if (request.IsActive)
        {
            customer.Activate();
        }
        else
        {
            customer.Deactivate();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
