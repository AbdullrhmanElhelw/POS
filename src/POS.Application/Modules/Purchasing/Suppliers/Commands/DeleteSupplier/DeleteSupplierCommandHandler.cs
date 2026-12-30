using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.DeleteSupplier;

public sealed class DeleteSupplierCommandHandler(IPurchasingRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSupplierCommand, Result>
{
    public async Task<Result> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await repository.GetSupplierAsync(request.Id, cancellationToken);
        if (supplier is null)
        {
            return Result.Failure(PurchasingErrors.SupplierNotFound);
        }

        if (await repository.IsSupplierInUseAsync(request.Id, cancellationToken))
        {
            return Result.Failure(PurchasingErrors.SupplierInUse);
        }

        repository.RemoveSupplier(supplier);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
