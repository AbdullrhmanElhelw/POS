using FluentValidation;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Warehouses;

/// <summary>Format rules first; the database uniqueness check only runs when the format is valid.</summary>
public abstract class WarehouseCommandValidator<T> : AbstractValidator<T> where T : IWarehouseFields
{
    protected WarehouseCommandValidator(IInventoryRepository repository)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(InventoryErrors.WarehouseNameRequired)
            .MaximumLength(Warehouse.NameMaxLength).WithMessage(InventoryErrors.WarehouseNameTooLong);

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage(InventoryErrors.WarehouseCodeRequired)
            .MaximumLength(Warehouse.CodeMaxLength).WithMessage(InventoryErrors.WarehouseCodeTooLong);

        RuleFor(x => x).MustAsync(async (x, ct) => !await repository.WarehouseCodeExistsAsync(x.Code.Trim().ToUpperInvariant(), x.ExcludedWarehouseId, ct))
            .WithMessage(InventoryErrors.WarehouseCodeDuplicate)
            .When(x => !string.IsNullOrWhiteSpace(x.Code) && x.Code.Trim().Length <= Warehouse.CodeMaxLength);
    }
}
