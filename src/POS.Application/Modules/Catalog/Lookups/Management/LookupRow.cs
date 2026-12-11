namespace POS.Application.Modules.Catalog.Lookups.Management;

/// <summary>One category, brand or unit with the number of products that use it.</summary>
public sealed record LookupRow(int Id, string Name, string? Symbol, int ProductCount, int? ParentId = null, string? ParentName = null);
