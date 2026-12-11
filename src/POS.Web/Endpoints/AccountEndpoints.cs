using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Antiforgery;
using POS.Domain.Audit;
using POS.Infrastructure.Identity;
using POS.Infrastructure.Persistence;

namespace POS.Web.Endpoints;

public static class AccountEndpoints
{
    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/account/logout", async (HttpContext context, IAntiforgery antiforgery, SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> users, PosDbContext db) =>
        {
            try
            {
                await antiforgery.ValidateRequestAsync(context);
            }
            catch (AntiforgeryValidationException)
            {
                return Results.BadRequest();
            }

            var userName = context.User.Identity?.Name;
            var userId = Guid.TryParse(users.GetUserId(context.User), out var id) ? id : (Guid?)null;
            await signInManager.SignOutAsync();
            if (userName is not null)
            {
                db.AuditLogs.Add(AuditLog.Record(userId, userName, AuditAction.Logout, "Login", null, null));
                await db.SaveChangesAsync();
            }

            return Results.LocalRedirect("/login");
        }).RequireAuthorization();

        return endpoints;
    }
}
