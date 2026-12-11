using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.SetSupplierActive;

public sealed class SetSupplierActiveCommandHandler(IPurchasingRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<SetSupplierActiveCommand, Result>
{
    public async Task<Result> Handle(SetSupplierActiveCommand request, CancellationToken cancellationToken)
    {
        var supplier = await repository.GetSupplierAsync(request.SupplierId, cancellationToken);
        if (supplier is null)
        {
            return Result.Failure(PurchasingErrors.SupplierNotFound);
        }

        if (request.IsActive)
        {
            supplier.Activate();
        }
        else
        {
            supplier.Deactivate();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
