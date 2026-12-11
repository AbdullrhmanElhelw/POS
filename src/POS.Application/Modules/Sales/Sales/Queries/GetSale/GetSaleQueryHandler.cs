using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Sales;

namespace POS.Application.Modules.Sales.Sales.Queries.GetSale;

public sealed class GetSaleQueryHandler(ISalesRepository repository) : IRequestHandler<GetSaleQuery, Result<SaleDto>>
{
    public async Task<Result<SaleDto>> Handle(GetSaleQuery request, CancellationToken cancellationToken)
    {
        var sale = await repository.GetSaleDtoAsync(request.SaleId, cancellationToken);
        return sale is null ? Result<SaleDto>.Failure(SalesErrors.NotFound) : Result<SaleDto>.Success(sale);
    }
}
