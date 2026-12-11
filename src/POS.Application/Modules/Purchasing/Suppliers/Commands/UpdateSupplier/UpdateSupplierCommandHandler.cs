using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.UpdateSupplier;

public sealed class UpdateSupplierCommandHandler(IPurchasingRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSupplierCommand, Result>
{
    public async Task<Result> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await repository.GetSupplierAsync(request.Id, cancellationToken);
        if (supplier is null)
        {
            return Result.Failure(PurchasingErrors.SupplierNotFound);
        }

        supplier.UpdateDetails(request.Name, request.Phone, request.Email, request.Address, request.TaxNumber);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
