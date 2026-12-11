using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Customers;

namespace POS.Application.Modules.Customers.Customers.Commands.RecordCustomerPayment;

/// <summary>A payment may not exceed what the customer owes, so a balance never goes negative by mistake.</summary>
public sealed class RecordCustomerPaymentCommandHandler(ICustomersRepository repository, IUnitOfWork unitOfWork, ICurrentUser currentUser)
    : IRequestHandler<RecordCustomerPaymentCommand, Result>
{
    public async Task<Result> Handle(RecordCustomerPaymentCommand request, CancellationToken cancellationToken)
    {
        if (await repository.GetCustomerAsync(request.CustomerId, cancellationToken) is null)
        {
            return Result.Failure(CustomerErrors.NotFound);
        }

        var balance = await repository.GetBalanceAsync(request.CustomerId, cancellationToken);
        if (request.Amount > balance)
        {
            return Result.Failure(CustomerErrors.PaymentExceedsBalance);
        }

        repository.AddLedgerEntry(CustomerLedgerEntry.Payment(
            request.CustomerId, request.Amount, request.Reference, request.Note, currentUser.UserId));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
