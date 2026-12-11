using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.RecordSupplierPayment;

/// <summary>A payment may not exceed what is owed, so a supplier balance never goes negative by mistake.</summary>
public sealed class RecordSupplierPaymentCommandHandler(IPurchasingRepository repository, IUnitOfWork unitOfWork, ICurrentUser currentUser)
    : IRequestHandler<RecordSupplierPaymentCommand, Result>
{
    public async Task<Result> Handle(RecordSupplierPaymentCommand request, CancellationToken cancellationToken)
    {
        if (await repository.GetSupplierAsync(request.SupplierId, cancellationToken) is null)
        {
            return Result.Failure(PurchasingErrors.SupplierNotFound);
        }

        var payable = await repository.GetPayableAsync(request.SupplierId, cancellationToken);
        if (request.Amount > payable)
        {
            return Result.Failure(PurchasingErrors.PaymentExceedsBalance);
        }

        repository.AddPayment(SupplierPayment.Record(
            request.SupplierId, request.Amount, request.Method, request.Reference, request.Note, currentUser.UserId));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
