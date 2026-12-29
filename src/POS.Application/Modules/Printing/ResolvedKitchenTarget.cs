namespace POS.Application.Modules.Printing;

/// <summary>Resolved printer configuration and station title (e.g., Kitchen/Bar name) for a kitchen ticket.</summary>
public sealed record ResolvedKitchenTarget(PrinterConfig Config, string StationName);
