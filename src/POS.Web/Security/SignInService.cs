using Microsoft.AspNetCore.Identity;
using POS.Domain.Audit;
using POS.Infrastructure.Identity;
using POS.Infrastructure.Persistence;

namespace POS.Web.Security;

public sealed class SignInService(
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signInManager,
    PosDbContext db) : ISignInService
{
    public async Task<SignInOutcome> SignInAsync(string userName, string password, bool rememberMe)
    {
        var name = userName.Trim();
        var user = await users.FindByNameAsync(name);
        if (user is null)
        {
            await RecordAsync(null, name, AuditAction.LoginFailed);
            return SignInOutcome.InvalidCredentials;
        }

        var check = await signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
        if (check.IsLockedOut)
        {
            await RecordAsync(user.Id, user.UserName, AuditAction.LoginLockedOut);
            return SignInOutcome.LockedOut;
        }

        if (!check.Succeeded)
        {
            await RecordAsync(user.Id, user.UserName, AuditAction.LoginFailed);
            return SignInOutcome.InvalidCredentials;
        }

        if (!user.IsActive)
        {
            await RecordAsync(user.Id, user.UserName, AuditAction.LoginFailed);
            return SignInOutcome.Inactive;
        }

        user.LastLoginAtUtc = DateTime.UtcNow;
        await users.UpdateAsync(user);
        await signInManager.SignInAsync(user, rememberMe);
        await RecordAsync(user.Id, user.UserName, AuditAction.LoginSucceeded);
        return SignInOutcome.Succeeded;
    }

    private async Task RecordAsync(Guid? userId, string? userName, AuditAction action)
    {
        db.AuditLogs.Add(AuditLog.Record(userId, userName, action, "Login", null, null));
        await db.SaveChangesAsync();
    }
}
