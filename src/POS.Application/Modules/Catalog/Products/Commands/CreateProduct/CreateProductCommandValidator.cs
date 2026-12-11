using POS.Application.Modules.Catalog.Products.Validation;

namespace POS.Application.Modules.Catalog.Products.Commands.CreateProduct;

public sealed class CreateProductCommandValidator(ICatalogRepository repository)
    : ProductCommandValidator<CreateProductCommand>(repository);
