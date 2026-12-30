using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Products.Commands.DeleteProduct;

public sealed class DeleteProductCommandHandler(ICatalogRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteProductCommand, Result>
{
    public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetProductAsync(request.Id, cancellationToken);
        if (product is null)
        {
            return Result.Failure(CatalogErrors.ProductNotFound);
        }

        if (await repository.IsProductInUseAsync(request.Id, cancellationToken))
        {
            return Result.Failure(CatalogErrors.ProductInUse);
        }

        repository.RemoveProduct(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
