using Microsoft.AspNetCore.Identity;
using POS.Application.Common.Abstractions;
using POS.Domain.Identity;
using POS.Infrastructure.Identity;
using POS.Infrastructure.Persistence;
using POS.Web.Security;

namespace POS.Web.Configuration;

public static class SecurityServiceCollectionExtensions
{
    public static IServiceCollection AddPosSecurity(this IServiceCollection services)
    {
        services.AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies(cookies => cookies.ApplicationCookie!.Configure(options =>
            {
                // A own cookie name: other ASP.NET apps on "localhost" share cookies across ports.
                options.Cookie.Name = "pos.auth";
                options.LoginPath = "/login";
                options.AccessDeniedPath = "/access-denied";
                options.ExpireTimeSpan = TimeSpan.FromHours(12);
                options.SlidingExpiration = true;
            }));

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.User.AllowedUserNameCharacters = string.Empty;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
            })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<PosDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        // Re-check the security stamp on every request so role, permission and deactivation changes apply at once.
        services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero);

        services.AddAuthorization(options =>
        {
            foreach (var permission in Permissions.All)
            {
                options.AddPolicy(permission, policy => policy.RequireClaim(PermissionClaim.Type, permission));
            }
        });
        services.AddCascadingAuthenticationState();

        services.AddScoped<ScopedUserAccessor>();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<ISignInService, SignInService>();
        return services;
    }
}
