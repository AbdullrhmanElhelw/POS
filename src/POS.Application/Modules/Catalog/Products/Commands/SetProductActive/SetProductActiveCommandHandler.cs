using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Products.Commands.SetProductActive;

public sealed class SetProductActiveCommandHandler(ICatalogRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<SetProductActiveCommand, Result>
{
    public async Task<Result> Handle(SetProductActiveCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetProductAsync(request.ProductId, cancellationToken);
        if (product is null)
        {
            return Result.Failure(CatalogErrors.ProductNotFound);
        }

        if (request.IsActive)
        {
            product.Activate();
        }
        else
        {
            product.Deactivate();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
