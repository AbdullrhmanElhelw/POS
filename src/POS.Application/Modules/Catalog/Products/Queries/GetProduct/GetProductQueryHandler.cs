using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Products.Queries.GetProduct;

public sealed class GetProductQueryHandler(ICatalogRepository repository)
    : IRequestHandler<GetProductQuery, Result<ProductDto>>
{
    public async Task<Result<ProductDto>> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var product = await repository.GetProductDtoAsync(request.ProductId, cancellationToken);
        return product is null
            ? Result<ProductDto>.Failure(CatalogErrors.ProductNotFound)
            : Result<ProductDto>.Success(product);
    }
}
