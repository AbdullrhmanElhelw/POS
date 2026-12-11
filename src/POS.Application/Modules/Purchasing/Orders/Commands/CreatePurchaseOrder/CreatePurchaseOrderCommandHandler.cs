using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Orders.Commands.CreatePurchaseOrder;

public sealed class CreatePurchaseOrderCommandHandler(IPurchasingRepository repository, IUnitOfWork unitOfWork, ICurrentUser currentUser)
    : IRequestHandler<CreatePurchaseOrderCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreatePurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        var lines = request.Lines.Select(l => new PurchaseLine(l.ProductId, l.Quantity, l.UnitCost));
        var order = PurchaseOrder.Create(request.SupplierId, request.WarehouseId, lines, request.Notes, currentUser.UserId);
        repository.AddOrder(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(order.Id);
    }
}
