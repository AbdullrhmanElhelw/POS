using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Common;
using POS.Domain.Customers;

namespace POS.Application.Modules.Customers.Customers.Commands.SaveDeliveryCustomer;

public sealed class SaveDeliveryCustomerCommandHandler(ICustomersRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveDeliveryCustomerCommand, Result<CustomerDto>>
{
    public async Task<Result<CustomerDto>> Handle(SaveDeliveryCustomerCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (request.CustomerId is { } id)
            {
                var existing = await repository.GetCustomerAsync(id, cancellationToken);
                if (existing is null)
                {
                    return Result<CustomerDto>.Failure(CustomerErrors.NotFound);
                }

                existing.UpdateDetails(
                    request.Name,
                    request.Phone,
                    existing.Email,
                    request.Address,
                    existing.Group,
                    existing.Notes,
                    existing.CreditLimit,
                    request.DeliveryZoneId);

                await unitOfWork.SaveChangesAsync(cancellationToken);
                var balance = await repository.GetBalanceAsync(existing.Id, cancellationToken);
                return Result<CustomerDto>.Success(new CustomerDto(
                    existing.Id, existing.Name, existing.Phone, existing.Email, existing.Address,
                    existing.Group, existing.Notes, existing.CreditLimit, existing.IsActive, balance, existing.DeliveryZoneId));
            }

            var created = Customer.Create(
                request.Name,
                request.Phone,
                null,
                request.Address,
                null,
                null,
                0m,
                request.DeliveryZoneId);

            repository.AddCustomer(created);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<CustomerDto>.Success(new CustomerDto(
                created.Id, created.Name, created.Phone, created.Email, created.Address,
                created.Group, created.Notes, created.CreditLimit, created.IsActive, 0m, created.DeliveryZoneId));
        }
        catch (DomainException ex)
        {
            return Result<CustomerDto>.Failure(ex.Message);
        }
    }
}
