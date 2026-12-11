namespace POS.Application.Modules.Dashboard;

/// <summary>The amount taken with one payment method; <see cref="Method"/> is Cash, Card or Credit.</summary>
public sealed record PaymentSliceDto(string Method, decimal Amount);
