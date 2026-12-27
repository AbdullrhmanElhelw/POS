namespace POS.Web.Licensing;

public static class LicenseGateMiddlewareExtensions
{
    public static IApplicationBuilder UseProductLicenseGate(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            var licenseService = context.RequestServices.GetRequiredService<ProductLicenseService>();
            if (!licenseService.IsEnforced || IsAllowedPath(context.Request.Path))
            {
                await next();
                return;
            }

            if (licenseService.GetStatus().IsValid)
            {
                await next();
                return;
            }

            context.Response.Redirect("/activate");
        });
    }

    private static bool IsAllowedPath(PathString path)
    {
        var value = path.Value ?? string.Empty;
        if (value.StartsWith("/activate", StringComparison.OrdinalIgnoreCase) ||
            value.StartsWith("/culture", StringComparison.OrdinalIgnoreCase) ||
            value.StartsWith("/health", StringComparison.OrdinalIgnoreCase) ||
            value.StartsWith("/_framework", StringComparison.OrdinalIgnoreCase) ||
            value.StartsWith("/_blazor", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return Path.HasExtension(value);
    }
}
