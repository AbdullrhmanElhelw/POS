using System.Text.Json;
using POS.Application.Common.Results;
using POS.Application.Modules.Branches.Commands.SaveBranch;
using POS.Application.Modules.Branches.Commands.UpdateHqSyncConfig;
using POS.Application.Modules.Catalog.Lookups;
using POS.Application.Modules.Catalog.Lookups.Management;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Dashboard.Queries.GetDashboardSummary;
using POS.Application.Modules.Identity.Roles.Commands.CreateRole;
using POS.Application.Modules.Inventory.Counts;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Application.Modules.Inventory.Warehouses.Queries.ListWarehouses;
using POS.Domain.Catalog;
using POS.Domain.Identity;
using POS.Domain.Inventory;
using POS.Domain.Settings;
using POS.UnitTests.Support;

namespace POS.UnitTests.Identity;

public sealed class GranularPermissionsTests : IAsyncLifetime
{
    private TestApp _app = null!;

    public async Task InitializeAsync() => _app = await TestApp.CreateAsync();

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public void All_permissions_are_unique_and_have_arabic_and_english_locale_labels()
    {
        Assert.Equal(Permissions.All.Count, Permissions.All.Distinct(StringComparer.Ordinal).Count());

        var localesDir = FindLocalesDirectory();
        var ar = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(localesDir, "ar.json")))!;
        var en = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(localesDir, "en.json")))!;

        foreach (var permission in Permissions.All)
        {
            var key = $"Perm.{permission}";
            Assert.True(ar.TryGetValue(key, out var arText) && !string.IsNullOrWhiteSpace(arText), $"Missing Arabic label for {key}");
            Assert.True(en.TryGetValue(key, out var enText) && !string.IsNullOrWhiteSpace(enText), $"Missing English label for {key}");
        }

        Assert.True(ar.ContainsKey("PermGroup.Restaurant"));
        Assert.True(en.ContainsKey("PermGroup.Restaurant"));
    }

    [Fact]
    public async Task Custom_role_can_be_created_with_granular_page_permissions()
    {
        _app.User.Permissions = [Permissions.UsersManage];

        string[] granularPermissions =
        [
            Permissions.CatalogLookupsView,
            Permissions.CatalogLookupsManage,
            Permissions.InventoryCountsView,
            Permissions.InventoryCountsManage,
            Permissions.TablesView,
            Permissions.TablesManage,
            Permissions.DeliveryDispatch,
            Permissions.DeliveryZonesView,
            Permissions.DeliveryZonesManage,
            Permissions.DeliveryDriversView,
            Permissions.DeliveryDriversManage,
            Permissions.AdvisorView,
            Permissions.PrintersManage,
            Permissions.BranchesManage,
            Permissions.SystemServerConnection,
            Permissions.SystemBackup,
        ];

        var result = await _app.Sender.Send(new CreateRoleCommand("OperationsLead", granularPermissions));

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Branches_commands_enforce_branches_manage_permission()
    {
        _app.User.Permissions = [Permissions.SettingsManage];

        var saveDenied = await _app.Sender.Send(new SaveBranchCommand(null, "فرع الساحل", "BR-01", PriceTier.Tier2));
        var syncDenied = await _app.Sender.Send(new UpdateHqSyncConfigCommand(SystemNodeRole.Headquarters, null, null, null));

        Assert.Contains(CommonErrors.Forbidden, saveDenied.Errors);
        Assert.Contains(CommonErrors.Forbidden, syncDenied.Errors);

        _app.User.Permissions = [Permissions.BranchesManage];

        var saveAllowed = await _app.Sender.Send(new SaveBranchCommand(null, "فرع الساحل", "BR-01", PriceTier.Tier2));
        var syncAllowed = await _app.Sender.Send(new UpdateHqSyncConfigCommand(SystemNodeRole.Headquarters, null, null, null));

        Assert.True(saveAllowed.IsSuccess);
        Assert.True(syncAllowed.IsSuccess);
    }

    [Fact]
    public async Task Granular_lookups_counts_advisor_and_printers_permissions_authorize_their_queries_and_commands()
    {
        var productId = (await _app.Sender.Send(new CreateProductCommand { Name = "شاي", CategoryId = 1, UnitId = 1 })).Value;
        var initialWarehouseId = (await _app.Sender.Send(new ListWarehousesQuery())).Value![0].Id;
        await _app.Sender.Send(new PostStockMovementCommand
        {
            ProductId = productId,
            WarehouseId = initialWarehouseId,
            Type = StockMovementType.OpeningBalance,
            Quantity = 5,
        });

        _app.User.Permissions = [Permissions.CatalogLookupsView];
        Assert.True((await _app.Sender.Send(new ListLookupsQuery(LookupKind.Category))).IsSuccess);
        Assert.True((await _app.Sender.Send(new GetCatalogLookupsQuery())).IsSuccess);
        Assert.Contains(CommonErrors.Forbidden, (await _app.Sender.Send(new SaveLookupCommand(LookupKind.Category, null, "مشويات", null))).Errors);

        _app.User.Permissions = [Permissions.CatalogLookupsManage];
        Assert.True((await _app.Sender.Send(new SaveLookupCommand(LookupKind.Category, null, "مشويات", null))).IsSuccess);

        _app.User.Permissions = [Permissions.InventoryCountsView];
        var warehouses = await _app.Sender.Send(new ListWarehousesQuery());
        Assert.True(warehouses.IsSuccess);
        Assert.True((await _app.Sender.Send(new ListStockCountsQuery())).IsSuccess);
        Assert.Contains(CommonErrors.Forbidden, (await _app.Sender.Send(new StartStockCountCommand(warehouses.Value![0].Id, null))).Errors);

        _app.User.Permissions = [Permissions.InventoryCountsManage];
        Assert.True((await _app.Sender.Send(new StartStockCountCommand(warehouses.Value![0].Id, "جرد تجريبي"))).IsSuccess);

        _app.User.Permissions = [Permissions.AdvisorView];
        Assert.True((await _app.Sender.Send(new GetDashboardSummaryQuery())).IsSuccess);

        _app.User.Permissions = [Permissions.PrintersManage];
        Assert.True((await _app.Sender.Send(new GetCatalogLookupsQuery())).IsSuccess);
    }

    private static string FindLocalesDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "POS.sln")))
        {
            dir = dir.Parent;
        }

        Assert.NotNull(dir);
        return Path.Combine(dir.FullName, "src", "POS.Web", "Localization", "Locales");
    }
}
