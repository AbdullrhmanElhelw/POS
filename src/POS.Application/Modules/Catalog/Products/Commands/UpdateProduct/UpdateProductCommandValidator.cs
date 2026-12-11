using POS.Application.Modules.Catalog.Products.Validation;

namespace POS.Application.Modules.Catalog.Products.Commands.UpdateProduct;

public sealed class UpdateProductCommandValidator(ICatalogRepository repository)
    : ProductCommandValidator<UpdateProductCommand>(repository);
