using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Products.Commands.UpdateProduct;

public sealed class UpdateProductCommandHandler(ICatalogRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProductCommand, Result>
{
    public async Task<Result> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetProductAsync(request.Id, cancellationToken);
        if (product is null)
        {
            return Result.Failure(CatalogErrors.ProductNotFound);
        }

        product.UpdateDetails(
            request.Name, request.Sku, request.Barcode, request.Description, request.CategoryId, request.BrandId, request.UnitId);
        product.SetExtraBarcodes(request.ExtraBarcodes);
        product.SetTaxAndDiscount(request.TaxRatePercent, request.DiscountAllowed);
        product.SetPack(request.PackName, request.PackSize);
        product.SetType(request.Type);
        product.ChangePricing(request.PurchaseCost, request.SellingPrice);
        product.SetTierPrices(request.SellingPrice2, request.SellingPrice3, request.SellingPrice4);
        product.ChangeMinimumStock(request.MinimumStock);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
