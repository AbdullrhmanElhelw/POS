using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Customers;

namespace POS.Application.Modules.Customers.Customers.Commands.DeleteCustomer;

public sealed class DeleteCustomerCommandHandler(ICustomersRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCustomerCommand, Result>
{
    public async Task<Result> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await repository.GetCustomerAsync(request.Id, cancellationToken);
        if (customer is null)
        {
            return Result.Failure(CustomerErrors.NotFound);
        }

        if (await repository.IsCustomerInUseAsync(request.Id, cancellationToken))
        {
            return Result.Failure(CustomerErrors.CustomerInUse);
        }

        repository.RemoveCustomer(customer);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
