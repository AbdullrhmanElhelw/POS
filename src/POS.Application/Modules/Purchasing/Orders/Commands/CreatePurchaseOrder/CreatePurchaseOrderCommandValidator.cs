using FluentValidation;
using POS.Application.Modules.Inventory;
using POS.Domain.Inventory;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Orders.Commands.CreatePurchaseOrder;

public sealed class CreatePurchaseOrderCommandValidator : AbstractValidator<CreatePurchaseOrderCommand>
{
    public CreatePurchaseOrderCommandValidator(IPurchasingRepository purchasing, IInventoryRepository inventory)
    {
        RuleFor(x => x.Notes).MaximumLength(PurchaseOrder.NotesMaxLength).WithMessage(PurchasingErrors.OrderNotesTooLong);
        RuleFor(x => x.Lines).NotEmpty().WithMessage(PurchasingErrors.OrderNeedsLines);
        RuleFor(x => x.Lines).Must(lines => lines.Select(l => l.ProductId).Distinct().Count() == lines.Count)
            .WithMessage(PurchasingErrors.OrderDuplicateProduct);

        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.Quantity).GreaterThan(0).WithMessage(PurchasingErrors.OrderQuantityInvalid);
            line.RuleFor(l => l.UnitCost).GreaterThanOrEqualTo(0).WithMessage(PurchasingErrors.OrderCostInvalid);
            line.RuleFor(l => l.ProductId).MustAsync((id, ct) => inventory.ProductExistsAsync(id, ct))
                .WithMessage(InventoryErrors.ProductNotFound);
        });

        RuleFor(x => x.SupplierId).MustAsync(async (id, ct) => (await purchasing.GetSupplierDtoAsync(id, ct)) is not null)
            .WithMessage(PurchasingErrors.SupplierNotFound);
        RuleFor(x => x.SupplierId).MustAsync(async (id, ct) => (await purchasing.GetSupplierDtoAsync(id, ct))?.IsActive != false)
            .WithMessage(PurchasingErrors.SupplierInactive);

        RuleFor(x => x.WarehouseId).MustAsync(async (id, ct) => (await inventory.GetWarehouseDtoAsync(id, ct)) is not null)
            .WithMessage(InventoryErrors.WarehouseNotFound);
        RuleFor(x => x.WarehouseId).MustAsync(async (id, ct) => (await inventory.GetWarehouseDtoAsync(id, ct))?.IsActive != false)
            .WithMessage(InventoryErrors.WarehouseInactive);
    }
}
