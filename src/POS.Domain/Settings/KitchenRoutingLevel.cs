namespace POS.Domain.Settings;

/// <summary>Determines the level at which kitchen prep tickets are routed to printers.</summary>
public enum KitchenRoutingLevel
{
    Category = 0,
    Kitchen = 1,
    Product = 2,
}
