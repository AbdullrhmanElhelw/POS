using POS.Domain.Common;

namespace POS.Domain.Purchasing;

public sealed class PurchaseOrderItem : Entity
{
    private PurchaseOrderItem()
    {
    }

    public int ProductId { get; private set; }

    public decimal OrderedQuantity { get; private set; }

    public decimal ReceivedQuantity { get; private set; }

    public decimal UnitCost { get; private set; }

    public decimal LineTotal => OrderedQuantity * UnitCost;

    public decimal RemainingQuantity => OrderedQuantity - ReceivedQuantity;

    internal static PurchaseOrderItem Create(PurchaseLine line)
    {
        if (line.Quantity <= 0)
        {
            throw new DomainException(PurchasingErrors.OrderQuantityInvalid);
        }

        if (line.UnitCost < 0)
        {
            throw new DomainException(PurchasingErrors.OrderCostInvalid);
        }

        return new PurchaseOrderItem { ProductId = line.ProductId, OrderedQuantity = line.Quantity, UnitCost = line.UnitCost };
    }

    internal void Receive(decimal quantity)
    {
        if (quantity <= 0 || quantity > RemainingQuantity)
        {
            throw new DomainException(PurchasingErrors.ReceiveTooMuch);
        }

        ReceivedQuantity += quantity;
    }
}
