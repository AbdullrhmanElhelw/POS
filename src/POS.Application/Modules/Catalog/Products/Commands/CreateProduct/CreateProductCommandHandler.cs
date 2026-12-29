using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Products.Commands.CreateProduct;

public sealed class CreateProductCommandHandler(ICatalogRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateProductCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = Product.Create(
            request.Name,
            request.Sku,
            request.Barcode,
            request.Description,
            request.CategoryId,
            request.BrandId,
            request.UnitId,
            request.PurchaseCost,
            request.SellingPrice,
            request.MinimumStock);

        product.SetExtraBarcodes(request.ExtraBarcodes);
        product.SetTaxAndDiscount(request.TaxRatePercent, request.DiscountAllowed);
        product.SetPack(request.PackName, request.PackSize);
        product.SetType(request.Type);
        product.SetTierPrices(request.SellingPrice2, request.SellingPrice3, request.SellingPrice4);
        repository.AddProduct(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(product.Id);
    }
}
