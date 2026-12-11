using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Orders.Queries.GetPurchaseOrder;

public sealed class GetPurchaseOrderQueryHandler(IPurchasingRepository repository)
    : IRequestHandler<GetPurchaseOrderQuery, Result<PurchaseOrderDto>>
{
    public async Task<Result<PurchaseOrderDto>> Handle(GetPurchaseOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await repository.GetOrderDtoAsync(request.OrderId, cancellationToken);
        return order is null
            ? Result<PurchaseOrderDto>.Failure(PurchasingErrors.OrderNotFound)
            : Result<PurchaseOrderDto>.Success(order);
    }
}
