using FluentValidation;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;

public sealed class PostStockMovementCommandValidator : AbstractValidator<PostStockMovementCommand>
{
    public PostStockMovementCommandValidator(IInventoryRepository repository)
    {
        RuleFor(x => x.Type).Must(PostStockMovementCommand.ManualTypes.Contains).WithMessage(InventoryErrors.MovementTypeNotAllowed);
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage(InventoryErrors.QuantityInvalid);
        RuleFor(x => x.Reference).MaximumLength(StockMovement.ReferenceMaxLength).WithMessage(InventoryErrors.ReferenceTooLong);
        RuleFor(x => x.Note).MaximumLength(StockMovement.NoteMaxLength).WithMessage(InventoryErrors.NoteTooLong);

        RuleFor(x => x.ProductId).MustAsync((id, ct) => repository.ProductExistsAsync(id, ct))
            .WithMessage(InventoryErrors.ProductNotFound);

        RuleFor(x => x.WarehouseId).MustAsync(async (id, ct) => (await repository.GetWarehouseDtoAsync(id, ct)) is not null)
            .WithMessage(InventoryErrors.WarehouseNotFound);

        RuleFor(x => x.WarehouseId).MustAsync(async (id, ct) => (await repository.GetWarehouseDtoAsync(id, ct))?.IsActive != false)
            .WithMessage(InventoryErrors.WarehouseInactive);
    }
}
