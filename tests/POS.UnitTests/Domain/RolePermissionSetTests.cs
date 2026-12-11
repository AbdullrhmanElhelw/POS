using POS.Domain.Common;
using POS.Domain.Identity;

namespace POS.UnitTests.Domain;

public class RolePermissionSetTests
{
    [Fact]
    public void Duplicates_are_removed()
    {
        var set = RolePermissionSet.Create(RoleNames.Cashier, [Permissions.ProductsView, Permissions.ProductsView]);

        Assert.Single(set.Permissions);
    }

    [Fact]
    public void Unknown_permission_is_rejected()
    {
        var exception = Assert.Throws<DomainException>(() => RolePermissionSet.Create(RoleNames.Cashier, ["Nope"]));

        Assert.Equal(IdentityErrors.PermissionInvalid, exception.ErrorCode);
    }

    [Fact]
    public void Admin_must_keep_every_permission()
    {
        var exception = Assert.Throws<DomainException>(() => RolePermissionSet.Create(RoleNames.Admin, [Permissions.ProductsView]));

        Assert.Equal(IdentityErrors.AdminMustManageUsers, exception.ErrorCode);
    }

    [Fact]
    public void Admin_role_name_check_is_case_insensitive()
    {
        var exception = Assert.Throws<DomainException>(() => RolePermissionSet.Create("admin", [Permissions.ProductsView]));

        Assert.Equal(IdentityErrors.AdminMustManageUsers, exception.ErrorCode);
    }

    [Fact]
    public void Admin_cannot_delete_their_own_full_access()
    {
        var admin = Guid.NewGuid();

        Assert.Throws<DomainException>(() => AdminRoleChangePolicy.EnsureAllowed(admin, admin, RoleNames.Admin, RoleNames.Manager));
        AdminRoleChangePolicy.EnsureAllowed(admin, admin, RoleNames.Manager, RoleNames.Cashier);
        AdminRoleChangePolicy.EnsureAllowed(admin, Guid.NewGuid(), RoleNames.Admin, RoleNames.Manager);
        AdminRoleChangePolicy.EnsureAllowed(admin, admin, RoleNames.Admin, RoleNames.Admin);
    }

    [Fact]
    public void A_user_cannot_deactivate_themselves_but_can_deactivate_others()
    {
        var me = Guid.NewGuid();

        Assert.Throws<DomainException>(() => UserDeactivationPolicy.EnsureAllowed(me, me, targetStaysActive: false));
        UserDeactivationPolicy.EnsureAllowed(me, Guid.NewGuid(), targetStaysActive: false);
        UserDeactivationPolicy.EnsureAllowed(me, me, targetStaysActive: true);
    }
}
