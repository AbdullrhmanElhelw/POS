using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Orders.Commands.CancelPurchaseOrder;

public sealed class CancelPurchaseOrderCommandHandler(IPurchasingRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelPurchaseOrderCommand, Result>
{
    public async Task<Result> Handle(CancelPurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await repository.GetOrderAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure(PurchasingErrors.OrderNotFound);
        }

        order.Cancel();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
