using Microsoft.AspNetCore.DataProtection;

namespace POS.Web.Configuration;

public static class DataProtectionServiceCollectionExtensions
{
    /// <summary>
    /// Keeps the encryption keys in a folder so login cookies and form tokens stay valid after the app restarts,
    /// and gives the antiforgery cookie its own name so it never clashes with another app on localhost.
    /// </summary>
    public static IServiceCollection AddPosDataProtection(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var configured = configuration["DataProtection:KeysDirectory"];
        var directory = Path.IsPathRooted(configured ?? string.Empty)
            ? configured!
            : Path.Combine(environment.ContentRootPath, configured ?? "App_Data/keys");
        Directory.CreateDirectory(directory);

        services.AddDataProtection()
            .SetApplicationName("GeneralPOS")
            .PersistKeysToFileSystem(new DirectoryInfo(directory));

        services.AddAntiforgery(options => options.Cookie.Name = "pos.af");
        return services;
    }
}
