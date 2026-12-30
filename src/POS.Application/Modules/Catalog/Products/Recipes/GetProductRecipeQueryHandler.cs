using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Products.Recipes;

public sealed class GetProductRecipeQueryHandler(ICatalogRepository catalog)
    : IRequestHandler<GetProductRecipeQuery, Result<ProductRecipeDto>>
{
    public async Task<Result<ProductRecipeDto>> Handle(GetProductRecipeQuery request, CancellationToken cancellationToken)
    {
        var recipe = await catalog.GetProductRecipeAsync(request.ProductId, cancellationToken);
        return recipe is null
            ? Result<ProductRecipeDto>.Failure(CatalogErrors.ProductNotFound)
            : Result<ProductRecipeDto>.Success(recipe);
    }
}
