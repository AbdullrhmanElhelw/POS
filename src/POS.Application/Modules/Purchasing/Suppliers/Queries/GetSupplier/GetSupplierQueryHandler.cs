using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Suppliers.Queries.GetSupplier;

public sealed class GetSupplierQueryHandler(IPurchasingRepository repository) : IRequestHandler<GetSupplierQuery, Result<SupplierDto>>
{
    public async Task<Result<SupplierDto>> Handle(GetSupplierQuery request, CancellationToken cancellationToken)
    {
        var supplier = await repository.GetSupplierDtoAsync(request.SupplierId, cancellationToken);
        return supplier is null
            ? Result<SupplierDto>.Failure(PurchasingErrors.SupplierNotFound)
            : Result<SupplierDto>.Success(supplier);
    }
}
