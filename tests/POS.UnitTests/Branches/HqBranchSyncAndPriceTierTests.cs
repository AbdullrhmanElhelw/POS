using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using POS.Application.Modules.Branches;
using POS.Application.Modules.Branches.Commands.SaveBranch;
using POS.Application.Modules.Branches.Commands.UpdateHqSyncConfig;
using POS.Application.Modules.Cash.Registers.Commands.CreateRegister;
using POS.Application.Modules.Cash.Shifts.Commands.OpenShift;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Application.Modules.Sales.Sales.Commands.CreateSale;
using POS.Application.Modules.Sales.Sales.Queries.GetSale;
using POS.Application.Modules.Settings.Commands.UpdateBusinessSettings;
using POS.Application.Modules.Settings.Queries.GetBusinessSettings;
using POS.Domain.Branches;
using POS.Domain.Catalog;
using POS.Domain.Identity;
using POS.Domain.Inventory;
using POS.Domain.Settings;
using POS.Infrastructure.Identity;
using POS.UnitTests.Support;

namespace POS.UnitTests.Branches;

public class HqBranchSyncAndPriceTierTests
{
    [Fact]
    public async Task Multiple_products_can_be_created_without_sku_while_duplicate_non_empty_sku_is_rejected()
    {
        await using var app = await TestApp.CreateAsync();

        var first = await app.Sender.Send(new CreateProductCommand
        {
            Name = "شاورما فراخ",
            Sku = "",
            CategoryId = 1,
            UnitId = 1,
            SellingPrice = 90,
        });
        var second = await app.Sender.Send(new CreateProductCommand
        {
            Name = "شاورما لحم",
            Sku = "   ",
            CategoryId = 1,
            UnitId = 1,
            SellingPrice = 110,
        });

        Assert.True(first.IsSuccess);
        Assert.True(second.IsSuccess);

        var withSku = await app.Sender.Send(new CreateProductCommand
        {
            Name = "بيبسي",
            Sku = "PEP-1",
            CategoryId = 1,
            UnitId = 1,
            SellingPrice = 20,
        });
        var dupSku = await app.Sender.Send(new CreateProductCommand
        {
            Name = "بيبسي دايت",
            Sku = "PEP-1",
            CategoryId = 1,
            UnitId = 1,
            SellingPrice = 20,
        });

        Assert.True(withSku.IsSuccess);
        Assert.False(dupSku.IsSuccess);
        Assert.Contains(CatalogErrors.SkuDuplicate, dupSku.Errors);
    }

    [Fact]
    public async Task Checkout_uses_active_branch_price_tier_and_falls_back_to_tier1_when_unset()
    {
        await using var app = await TestApp.CreateAsync();
        app.User.UserId = Guid.NewGuid();

        var productId = (await app.Sender.Send(new CreateProductCommand
        {
            Name = "برجر كلاسيك",
            Sku = "",
            CategoryId = 1,
            UnitId = 1,
            PurchaseCost = 70,
            SellingPrice = 150,
            SellingPrice2 = 220,
            SellingPrice3 = 180,
            SellingPrice4 = null,
        })).Value;

        await app.Sender.Send(new PostStockMovementCommand
        {
            ProductId = productId,
            WarehouseId = 1,
            Type = StockMovementType.OpeningBalance,
            Quantity = 20,
        });

        var register = (await app.Sender.Send(new CreateRegisterCommand { Name = "R1" })).Value;
        await app.Sender.Send(new OpenShiftCommand(register, 100));

        // Switch branch to Tier 2 (e.g. North Coast) -> 220
        await app.Sender.Send(new UpdateBusinessSettingsCommand("فرع الساحل", 0, null, ActivePriceTier: PriceTier.Tier2));
        var saleTier2Id = (await app.Sender.Send(new CreateSaleCommand
        {
            WarehouseId = 1,
            Lines = [new SaleLineRequest(productId, 1, 0)],
            CashTendered = 220,
            SubmissionId = Guid.NewGuid(),
        })).Value;
        var saleTier2 = (await app.Sender.Send(new GetSaleQuery(saleTier2Id))).Value!;
        Assert.Equal(220m, saleTier2.Total);

        // Switch branch to Tier 4 (unset on product) -> falls back cleanly to Tier 1 (150)
        await app.Sender.Send(new UpdateBusinessSettingsCommand("فرع آخر", 0, null, ActivePriceTier: PriceTier.Tier4));
        var saleTier4Id = (await app.Sender.Send(new CreateSaleCommand
        {
            WarehouseId = 1,
            Lines = [new SaleLineRequest(productId, 1, 0)],
            CashTendered = 150,
            SubmissionId = Guid.NewGuid(),
        })).Value;
        var saleTier4 = (await app.Sender.Send(new GetSaleQuery(saleTier4Id))).Value!;
        Assert.Equal(150m, saleTier4.Total);
    }

    [Fact]
    public void Validators_reject_missing_branch_fields_and_missing_hq_url_in_branch_mode()
    {
        var branchValidator = new SaveBranchCommandValidator();
        var invalidBranch = branchValidator.Validate(new SaveBranchCommand(null, "", "", (PriceTier)99));
        Assert.False(invalidBranch.IsValid);
        Assert.Contains(invalidBranch.Errors, e => e.ErrorMessage == BranchErrors.NameRequired);
        Assert.Contains(invalidBranch.Errors, e => e.ErrorMessage == BranchErrors.CodeRequired);
        Assert.Contains(invalidBranch.Errors, e => e.ErrorMessage == BranchErrors.PriceTierInvalid);

        var syncValidator = new UpdateHqSyncConfigCommandValidator();
        var invalidSync = syncValidator.Validate(new UpdateHqSyncConfigCommand(SystemNodeRole.Branch, "", "", ""));
        Assert.False(invalidSync.IsValid);
        Assert.Contains(invalidSync.Errors, e => e.ErrorMessage == BranchErrors.HqUrlRequired);
        Assert.Contains(invalidSync.Errors, e => e.ErrorMessage == BranchErrors.CodeRequired);
        Assert.Contains(invalidSync.Errors, e => e.ErrorMessage == BranchErrors.SyncKeyRequired);
    }

    [Fact]
    public async Task Hq_builds_branch_specific_package_and_branch_applies_catalog_users_and_price_tier_idempotently()
    {
        await using var hqApp = await TestApp.CreateAsync();
        await using var sahelApp = await TestApp.CreateAsync();

        var hqSync = hqApp.Services.GetRequiredService<IBranchesSyncService>();
        var sahelSync = sahelApp.Services.GetRequiredService<IBranchesSyncService>();

        // 1. Configure HQ node role and create two branches: SAHEL (Tier 2) and TAGAMO (Tier 1)
        await hqApp.Sender.Send(new UpdateHqSyncConfigCommand(SystemNodeRole.Headquarters, null, null, null));
        var sahelId = (await hqApp.Sender.Send(new SaveBranchCommand(null, "فرع الساحل", "SAHEL", PriceTier.Tier2))).Value;
        var tagamoId = (await hqApp.Sender.Send(new SaveBranchCommand(null, "فرع التجمع", "TAGAMO", PriceTier.Tier1))).Value;

        var branches = await hqSync.GetBranchesAsync();
        var sahelBranch = branches.Single(b => b.Id == sahelId);

        // 2. Add products in HQ (one with SKU, one without SKU) with multi-tier prices
        await hqApp.Sender.Send(new CreateProductCommand
        {
            Name = "بيتزا مارجريتا",
            Sku = "PZ-01",
            CategoryId = 1,
            UnitId = 1,
            PurchaseCost = 60,
            SellingPrice = 140,
            SellingPrice2 = 210,
        });
        await hqApp.Sender.Send(new CreateProductCommand
        {
            Name = "كريب نوتيلا",
            Sku = "",
            CategoryId = 1,
            UnitId = 1,
            PurchaseCost = 35,
            SellingPrice = 85,
            SellingPrice2 = 125,
        });

        // 3. Seed roles & branch-specific users in HQ database
        var cashierRole = new ApplicationRole
        {
            Id = Guid.NewGuid(),
            Name = RoleNames.Cashier,
            NormalizedName = RoleNames.Cashier.ToUpperInvariant(),
            ConcurrencyStamp = Guid.NewGuid().ToString(),
        };
        hqApp.Db.Roles.Add(cashierRole);

        var sahelUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "cashier_sahel",
            NormalizedUserName = "CASHIER_SAHEL",
            FullName = "كاشير الساحل",
            PasswordHash = "HASHED-PW-1",
            SecurityStamp = Guid.NewGuid().ToString(),
            ConcurrencyStamp = Guid.NewGuid().ToString(),
            IsActive = true,
            BranchId = sahelId,
        };
        var tagamoUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = "cashier_tagamo",
            NormalizedUserName = "CASHIER_TAGAMO",
            FullName = "كاشير التجمع",
            PasswordHash = "HASHED-PW-2",
            SecurityStamp = Guid.NewGuid().ToString(),
            ConcurrencyStamp = Guid.NewGuid().ToString(),
            IsActive = true,
            BranchId = tagamoId,
        };
        hqApp.Db.Users.AddRange(sahelUser, tagamoUser);
        hqApp.Db.UserRoles.AddRange(
            new Microsoft.AspNetCore.Identity.IdentityUserRole<Guid> { UserId = sahelUser.Id, RoleId = cashierRole.Id },
            new Microsoft.AspNetCore.Identity.IdentityUserRole<Guid> { UserId = tagamoUser.Id, RoleId = cashierRole.Id });
        await hqApp.Db.SaveChangesAsync();

        // 4. Invalid sync key is rejected
        var unauthorized = await hqSync.BuildHqPackageAsync("SAHEL", "wrong-key");
        Assert.False(unauthorized.IsSuccess);
        Assert.Contains(BranchErrors.SyncUnauthorized, unauthorized.Errors);

        // 5. Valid pull builds package with ONLY Sahel's user and all shared products
        var pkgResult = await hqSync.BuildHqPackageAsync("SAHEL", sahelBranch.SyncKey);
        Assert.True(pkgResult.IsSuccess);
        var pkg = pkgResult.Value!;
        Assert.Equal(PriceTier.Tier2, pkg.PriceTier);
        Assert.Single(pkg.Users);
        Assert.Equal("cashier_sahel", pkg.Users[0].UserName);

        // 6. Apply package to Sahel local database (twice, to prove idempotency without duplicates)
        var apply1 = await sahelSync.ApplyPackageAsync(pkg);
        var apply2 = await sahelSync.ApplyPackageAsync(pkg);
        Assert.True(apply1.IsSuccess);
        Assert.True(apply2.IsSuccess);

        var sahelProducts = await sahelApp.Db.Products.AsNoTracking().ToListAsync();
        Assert.Contains(sahelProducts, p => p.Name == "بيتزا مارجريتا" && p.SellingPrice2 == 210m);
        Assert.Contains(sahelProducts, p => p.Name == "كريب نوتيلا" && p.Sku == string.Empty && p.SellingPrice2 == 125m);
        Assert.Equal(1, sahelProducts.Count(p => p.Name == "كريب نوتيلا"));

        var sahelUsers = await sahelApp.Db.Users.AsNoTracking().ToListAsync();
        Assert.Contains(sahelUsers, u => u.UserName == "cashier_sahel" && u.PasswordHash == "HASHED-PW-1");
        Assert.DoesNotContain(sahelUsers, u => u.UserName == "cashier_tagamo");

        var sahelSettings = (await sahelApp.Sender.Send(new GetBusinessSettingsQuery())).Value!;
        Assert.Equal(PriceTier.Tier2, sahelSettings.ActivePriceTier);
        Assert.Equal("فرع الساحل", sahelSettings.BranchDisplayName);
    }
}
