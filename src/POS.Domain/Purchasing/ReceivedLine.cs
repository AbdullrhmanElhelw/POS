namespace POS.Domain.Purchasing;

/// <summary>A quantity of one ordered product that physically arrived.</summary>
public sealed record ReceivedLine(int ProductId, decimal Quantity);
