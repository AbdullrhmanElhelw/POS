using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using POS.Infrastructure.Identity;
using POS.Infrastructure.Persistence;

namespace POS.UnitTests.Identity;

public sealed class IdentitySeederTests
{
    [Fact]
    public async Task SeedAsync_ResetsExistingAdministratorOnlyWhenEnabled()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection();
        services.AddDbContext<PosDbContext>(options => options.UseSqlite(connection));
        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<PosDbContext>()
            .AddDefaultTokenProviders();
        services.AddScoped<IdentitySeeder>();

        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PosDbContext>();
        await db.Database.EnsureCreatedAsync();

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var seeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();

        await seeder.SeedAsync("admin", "InitialPass123");
        var admin = await users.FindByNameAsync("admin");
        Assert.NotNull(admin);
        Assert.True(await users.CheckPasswordAsync(admin, "InitialPass123"));

        await seeder.SeedAsync("admin", "NewPassword456");
        admin = await users.FindByNameAsync("admin");
        Assert.NotNull(admin);
        Assert.True(await users.CheckPasswordAsync(admin, "InitialPass123"));
        Assert.False(await users.CheckPasswordAsync(admin, "NewPassword456"));

        await seeder.SeedAsync("admin", "NewPassword456", resetExistingAdminPassword: true);
        admin = await users.FindByNameAsync("admin");
        Assert.NotNull(admin);
        Assert.False(await users.CheckPasswordAsync(admin, "InitialPass123"));
        Assert.True(await users.CheckPasswordAsync(admin, "NewPassword456"));
    }
}
