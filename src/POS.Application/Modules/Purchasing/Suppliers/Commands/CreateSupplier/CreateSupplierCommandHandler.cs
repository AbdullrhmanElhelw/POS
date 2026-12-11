using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.CreateSupplier;

public sealed class CreateSupplierCommandHandler(IPurchasingRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateSupplierCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = Supplier.Create(request.Name, request.Phone, request.Email, request.Address, request.TaxNumber);
        repository.AddSupplier(supplier);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(supplier.Id);
    }
}
