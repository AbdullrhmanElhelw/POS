using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using POS.Application.Common.Abstractions;
using POS.Application.Modules.Backup;
using POS.Application.Modules.Catalog;
using POS.Application.Modules.Catalog.Products;
using POS.Application.Modules.Catalog.Lookups.Management;
using POS.Infrastructure.Backup;
using POS.Application.Modules.Inventory;
using POS.Application.Modules.Inventory.Counts;
using POS.Infrastructure.Inventory;
using POS.Application.Modules.Identity;
using POS.Infrastructure.Catalog;
using POS.Infrastructure.Identity;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PosDb")
            ?? throw new InvalidOperationException("Connection string 'PosDb' is not configured.");

        services.AddScoped<POS.Application.Common.Abstractions.ISampleDataLoader, Persistence.Seed.SampleDataLoader>();
        services.AddScoped<AuditSaveChangesInterceptor>();
        services.AddSingleton<POS.Application.Modules.Printing.IPrinterTransport, Printing.PrinterTransport>();
        services.AddSingleton<POS.Application.Modules.Printing.IInstalledPrinterService, Printing.InstalledPrinterService>();
        services.AddScoped<POS.Application.Modules.Printing.IKitchenPrinterRoutingService, Printing.KitchenPrinterRoutingService>();
        services.AddDbContext<PosDbContext>((provider, options) => options
            .UseSqlServer(connectionString)
            .AddInterceptors(provider.GetRequiredService<AuditSaveChangesInterceptor>()));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<PosDbContext>());
        services.AddScoped<ICatalogRepository, CatalogRepository>();
        services.AddScoped<ILookupRepository, LookupRepository>();
        services.Configure<ProductImageOptions>(configuration.GetSection(ProductImageOptions.SectionName));
        services.AddSingleton<FileProductImageStore>();
        services.AddSingleton<IProductImageStore>(sp => sp.GetRequiredService<FileProductImageStore>());
        services.AddScoped<IStockCountRepository, StockCountRepository>();
        services.Configure<BackupOptions>(configuration.GetSection(BackupOptions.SectionName));
        services.AddScoped<IBackupService, SqlServerBackupService>();
        services.AddHostedService<DailyBackupWorker>();
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<POS.Application.Modules.Purchasing.IPurchasingRepository, Purchasing.PurchasingRepository>();
        services.AddScoped<POS.Application.Modules.Customers.ICustomersRepository, Customers.CustomersRepository>();
        services.AddScoped<POS.Application.Modules.Cash.ICashRepository, Cash.CashRepository>();
        services.AddScoped<POS.Application.Modules.Sales.ISalesRepository, Sales.SalesRepository>();
        services.AddScoped<POS.Application.Modules.Restaurant.IExtendedPosService, Sales.ExtendedPosService>();
        services.AddScoped<POS.Application.Modules.Settings.IBusinessSettingsRepository, Settings.BusinessSettingsRepository>();
        services.AddScoped<POS.Application.Modules.Audit.IAuditRepository, Audit.AuditRepository>();
        services.AddScoped<POS.Application.Modules.Reports.IReportsRepository, Reports.ReportsRepository>();
        services.AddScoped<POS.Application.Modules.Expenses.IExpensesRepository, Expenses.ExpensesRepository>();
        services.AddScoped<POS.Application.Modules.Dashboard.IDashboardReader, Dashboard.DashboardReader>();
        services.AddScoped<IdentitySeeder>();
        services.AddScoped<IIdentityGateway, IdentityGateway>();
        services.AddScoped<POS.Application.Modules.Branches.IBranchesSyncService, Branches.BranchesSyncService>();
        services.AddScoped<POS.Application.Modules.Leads.IDemoRequestRepository, Leads.DemoRequestRepository>();
        return services;
    }
}
