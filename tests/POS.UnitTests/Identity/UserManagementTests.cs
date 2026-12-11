using POS.Application.Common.Results;
using POS.Application.Modules.Identity.Roles.Commands.SetRolePermissions;
using POS.Application.Modules.Identity.Roles.Queries.GetRoles;
using POS.Application.Modules.Identity.Users.Commands.CreateUser;
using POS.Application.Modules.Identity.Users.Commands.ResetUserPassword;
using POS.Application.Modules.Identity.Users.Commands.UpdateUser;
using POS.Application.Modules.Identity.Users.Queries.GetUser;
using POS.Application.Modules.Identity.Users.Queries.SearchUsers;
using POS.Domain.Identity;
using POS.UnitTests.Support;

namespace POS.UnitTests.Identity;

public class UserManagementTests : IAsyncLifetime
{
    private TestApp _app = null!;

    private FakeIdentityGateway _gateway => _app.Gateway;

    private FakeCurrentUser _user => _app.User;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _user.Permissions = [Permissions.UsersManage];
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private static CreateUserCommand NewUser() => new() { UserName = "cashier.1", FullName = "كاشير", RoleName = RoleNames.Cashier, Password = "Passw0rd" };

    private static UpdateUserCommand Update(Guid id, bool isActive = true) =>
        new() { Id = id, UserName = "cashier.1", FullName = "كاشير", RoleName = RoleNames.Cashier, IsActive = isActive };

    [Fact]
    public async Task Create_trims_and_forwards_valid_input()
    {
        var result = await _app.Sender.Send(NewUser() with { UserName = " cashier.1 ", FullName = " كاشير " });

        Assert.True(result.IsSuccess);
        var created = Assert.Single(_gateway.Created);
        Assert.Equal("cashier.1", created.UserName);
        Assert.Equal("كاشير", created.FullName);
    }

    [Fact]
    public async Task Create_requires_a_password_and_valid_fields()
    {
        var result = await _app.Sender.Send(new CreateUserCommand { UserName = "bad name" });

        Assert.Contains(IdentityErrors.UserNameInvalid, result.Errors);
        Assert.Contains(IdentityErrors.FullNameRequired, result.Errors);
        Assert.Contains(IdentityErrors.RoleRequired, result.Errors);
        Assert.Contains(IdentityErrors.PasswordRequired, result.Errors);
        Assert.Empty(_gateway.Created);
    }

    [Fact]
    public async Task Everything_requires_the_manage_users_permission()
    {
        _user.Permissions = [Permissions.ProductsView];

        Assert.Contains(CommonErrors.Forbidden, (await _app.Sender.Send(NewUser())).Errors);
        Assert.Contains(CommonErrors.Forbidden, (await _app.Sender.Send(Update(Guid.NewGuid()))).Errors);
        Assert.Contains(CommonErrors.Forbidden, (await _app.Sender.Send(new ResetUserPasswordCommand(Guid.NewGuid(), "Passw0rd"))).Errors);
        Assert.Contains(CommonErrors.Forbidden, (await _app.Sender.Send(new SetRolePermissionsCommand(RoleNames.Cashier, []))).Errors);
        Assert.Contains(CommonErrors.Forbidden, (await _app.Sender.Send(new SearchUsersQuery())).Errors);
        Assert.Contains(CommonErrors.Forbidden, (await _app.Sender.Send(new GetUserQuery(Guid.NewGuid()))).Errors);
        Assert.Contains(CommonErrors.Forbidden, (await _app.Sender.Send(new GetRolesQuery())).Errors);
        Assert.Empty(_gateway.Created);
    }

    [Fact]
    public async Task A_user_cannot_deactivate_themselves()
    {
        var id = Guid.NewGuid();
        _user.UserId = id;

        var result = await _app.Sender.Send(Update(id, isActive: false));

        Assert.Contains(IdentityErrors.CannotDeactivateSelf, result.Errors);
    }

    [Fact]
    public async Task An_admin_cannot_demote_their_own_account()
    {
        var id = Guid.NewGuid();
        _user.UserId = id;

        var result = await _app.Sender.Send(Update(id) with { RoleName = RoleNames.Manager });

        Assert.Contains(IdentityErrors.CannotDemoteSelf, result.Errors);
    }

    [Fact]
    public async Task Admin_role_must_keep_the_manage_users_permission()
    {
        var result = await _app.Sender.Send(new SetRolePermissionsCommand(RoleNames.Admin, [Permissions.ProductsView]));

        Assert.Contains(IdentityErrors.AdminMustManageUsers, result.Errors);
        Assert.Empty(_gateway.PermissionChanges);
    }

    [Fact]
    public async Task Unknown_permissions_are_rejected()
    {
        var result = await _app.Sender.Send(new SetRolePermissionsCommand(RoleNames.Cashier, ["Nope.Nothing"]));

        Assert.Contains(IdentityErrors.PermissionInvalid, result.Errors);
    }

    [Fact]
    public async Task Valid_role_permissions_are_forwarded()
    {
        var result = await _app.Sender.Send(new SetRolePermissionsCommand(RoleNames.Cashier, [Permissions.ProductsView, Permissions.ProductsCreate]));

        Assert.True(result.IsSuccess);
        Assert.Equal(RoleNames.Cashier, Assert.Single(_gateway.PermissionChanges).Role);
    }
}
