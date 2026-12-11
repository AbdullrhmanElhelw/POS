using Microsoft.AspNetCore.Antiforgery;

namespace POS.Web.Configuration;

public static class LoginAntiforgeryRecoveryMiddleware
{
    /// <summary>
    /// A login form that is stale (old tab, app restarted, already signed in, double submit) must not show a raw
    /// antiforgery error. The user is sent to a fresh login page, or to the dashboard if already signed in.
    /// The login page is also never cached, so the browser always gets a form with a current token.
    /// </summary>
    public static IApplicationBuilder UseLoginAntiforgeryRecovery(this IApplicationBuilder app) =>
        app.Use(async (context, next) =>
        {
            var isLogin = context.Request.Path.Equals("/login", StringComparison.OrdinalIgnoreCase);
            if (isLogin)
            {
                context.Response.Headers.CacheControl = "no-store, no-cache";
                context.Response.Headers.Pragma = "no-cache";
            }

            var feature = context.Features.Get<IAntiforgeryValidationFeature>();
            if (isLogin && HttpMethods.IsPost(context.Request.Method) && feature is { IsValid: false })
            {
                context.Response.Redirect(context.User.Identity?.IsAuthenticated == true ? "/dashboard" : "/login");
                return;
            }

            await next();
        });
}
