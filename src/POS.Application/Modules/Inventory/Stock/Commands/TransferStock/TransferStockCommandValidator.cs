using FluentValidation;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Stock.Commands.TransferStock;

public sealed class TransferStockCommandValidator : AbstractValidator<TransferStockCommand>
{
    public TransferStockCommandValidator(IInventoryRepository repository)
    {
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage(InventoryErrors.QuantityInvalid);
        RuleFor(x => x.Note).MaximumLength(StockMovement.NoteMaxLength).WithMessage(InventoryErrors.NoteTooLong);
        RuleFor(x => x).Must(x => x.FromWarehouseId != x.ToWarehouseId).WithMessage(InventoryErrors.TransferSameWarehouse);

        RuleFor(x => x.ProductId).MustAsync((id, ct) => repository.ProductExistsAsync(id, ct))
            .WithMessage(InventoryErrors.ProductNotFound);

        RuleFor(x => x.FromWarehouseId).MustAsync(async (id, ct) => (await repository.GetWarehouseDtoAsync(id, ct)) is not null)
            .WithMessage(InventoryErrors.WarehouseNotFound);

        RuleFor(x => x.ToWarehouseId).MustAsync(async (id, ct) => (await repository.GetWarehouseDtoAsync(id, ct)) is not null)
            .WithMessage(InventoryErrors.WarehouseNotFound);

        RuleFor(x => x.ToWarehouseId).MustAsync(async (id, ct) => (await repository.GetWarehouseDtoAsync(id, ct))?.IsActive != false)
            .WithMessage(InventoryErrors.WarehouseInactive);
    }
}
