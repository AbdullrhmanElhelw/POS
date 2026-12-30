using POS.Domain.Identity;

namespace POS.Web.Components.Pages.Roles;

/// <summary>Groups the flat permission list by module so the role editor can show one card per module.</summary>
public static class PermissionGroups
{
    public static IReadOnlyList<PermissionGroup> Build() =>
        Permissions.All
            .GroupBy(p => Module(p))
            .Select(g => new PermissionGroup(g.Key, g.ToList()))
            .ToList();

    private static string Module(string permission) => permission.Split('.')[0] switch
    {
        "Catalog" => "Products",
        "CashShift" => "Cash",
        "Suppliers" => "Purchases",
        "Tables" or "Delivery" => "Restaurant",
        "Advisor" => "Reports",
        "Printers" or "Branches" or "System" => "Settings",
        var other => other,
    };
}
