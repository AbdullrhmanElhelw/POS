using System.Net;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using POS.Application;
using POS.Infrastructure;
using POS.Infrastructure.Identity;
using POS.Web.Configuration;
using POS.Infrastructure.Persistence;
using POS.Infrastructure.Persistence.Seed;
using POS.Web.Components;
using POS.Web.Endpoints;
using POS.Web.Licensing;
using POS.Web.Localization;

var builder = WebApplication.CreateBuilder(args);

// Log files: one per day under App_Data/logs (change with Logging:File:Directory), kept for 14 days. Filters in the
// Logging section apply to the file too, so Information and above are written by default.
var logDirectory = builder.Configuration["Logging:File:Directory"] ?? Path.Combine(builder.Environment.ContentRootPath, "App_Data", "logs");
builder.Logging.AddProvider(new POS.Web.Logging.FileLoggerProvider(logDirectory, builder.Configuration.GetValue("Logging:File:RetentionDays", 14)));

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddJsonLocalization();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSingleton<POS.Application.Modules.Printing.IReceiptImageRenderer, POS.Web.Printing.ReceiptImageRenderer>();
builder.Services.AddPosSecurity();
builder.Services.AddPosDataProtection(builder.Configuration, builder.Environment);
builder.Services.AddSingleton<ProductLicenseService>();
builder.Services.AddScoped<POS.Web.Components.Shared.ToastService>();
builder.Services.AddHealthChecks()
    .AddCheck("application", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy(), tags: ["live"])
    .AddCheck<DatabaseConnectivityHealthCheck>("database", tags: ["ready"]);
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardLimit = 1;
    options.RequireHeaderSymmetry = true;

    // Keep ASP.NET Core's loopback defaults. Additional proxies must be explicitly trusted here.
    foreach (var proxy in builder.Configuration.GetSection("ForwardedHeaders:KnownProxies").Get<string[]>() ?? [])
    {
        if (!IPAddress.TryParse(proxy, out var address))
        {
            throw new InvalidOperationException($"ForwardedHeaders:KnownProxies contains an invalid IP address: '{proxy}'.");
        }

        options.KnownProxies.Add(address);
    }
});

var app = builder.Build();

app.UseForwardedHeaders();

// Arabic is the default; the language switcher stores the choice in a cookie.
app.UseRequestLocalization(options =>
{
    options.DefaultRequestCulture = new RequestCulture(SupportedCultures.Default);
    options.SupportedCultures = SupportedCultures.CultureInfos;
    options.SupportedUICultures = SupportedCultures.CultureInfos;
    options.RequestCultureProviders = [new CookieRequestCultureProvider()];
});

if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await using var migrationScope = app.Services.CreateAsyncScope();
    var migrationDb = migrationScope.ServiceProvider.GetRequiredService<PosDbContext>();
    await migrationDb.Database.MigrateAsync();
}

// Reference data and built-in roles must also be initialized when a deployment applies SQL migrations
// separately and sets Database:MigrateOnStartup=false.
await using (var seedScope = app.Services.CreateAsyncScope())
{
    var db = seedScope.ServiceProvider.GetRequiredService<PosDbContext>();
    await DatabaseSeeder.SeedAsync(db);
    if (app.Configuration.GetValue<bool>("Seed:SampleData"))
    {
        await SampleDataSeeder.SeedAsync(db);
    }

    await seedScope.ServiceProvider.GetRequiredService<IdentitySeeder>().SeedAsync(
        app.Configuration["Seed:AdminUserName"] ?? "admin",
        app.Configuration["Seed:AdminPassword"],
        app.Configuration.GetValue<bool>("Seed:ResetExistingAdminPassword"));
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.UseLoginAntiforgeryRecovery();

app.MapStaticAssets();
app.UseProductLicenseGate();
app.MapCultureEndpoints();
app.MapAccountEndpoints();
app.MapExportEndpoints();
app.MapMediaEndpoints();
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});
app.MapHealthChecks("/health", new HealthCheckOptions
{
    Predicate = _ => true
});
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
