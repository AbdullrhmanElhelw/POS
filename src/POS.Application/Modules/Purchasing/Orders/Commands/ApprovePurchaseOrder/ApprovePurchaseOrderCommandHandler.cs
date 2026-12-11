using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Orders.Commands.ApprovePurchaseOrder;

public sealed class ApprovePurchaseOrderCommandHandler(IPurchasingRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<ApprovePurchaseOrderCommand, Result>
{
    public async Task<Result> Handle(ApprovePurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await repository.GetOrderAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            return Result.Failure(PurchasingErrors.OrderNotFound);
        }

        order.Approve();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
