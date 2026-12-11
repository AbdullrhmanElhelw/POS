namespace POS.Application.Modules.Catalog.Lookups;

public sealed record CatalogLookups(
    IReadOnlyList<LookupItem> Categories,
    IReadOnlyList<LookupItem> Brands,
    IReadOnlyList<LookupItem> Units);
