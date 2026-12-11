using POS.Domain.Common;

namespace POS.Domain.Purchasing;

public sealed class PurchaseReturnItem : Entity
{
    private PurchaseReturnItem()
    {
    }

    public int ProductId { get; private set; }

    public decimal Quantity { get; private set; }

    public decimal UnitCost { get; private set; }

    public decimal LineTotal => decimal.Round(Quantity * UnitCost, 2, MidpointRounding.AwayFromZero);

    internal static PurchaseReturnItem From(PurchaseReturnLine line)
    {
        if (line.Quantity <= 0)
        {
            throw new DomainException(PurchasingErrors.ReturnQuantityInvalid);
        }

        if (line.UnitCost < 0)
        {
            throw new DomainException(PurchasingErrors.ReturnCostInvalid);
        }

        return new PurchaseReturnItem { ProductId = line.ProductId, Quantity = line.Quantity, UnitCost = line.UnitCost };
    }
}
