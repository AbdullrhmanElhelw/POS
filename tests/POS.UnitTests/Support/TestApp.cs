using Microsoft.Extensions.DependencyInjection;
using POS.Application;
using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Modules.Cash;
using POS.Application.Modules.Catalog;
using POS.Application.Modules.Customers;
using POS.Application.Modules.Expenses;
using POS.Application.Modules.Identity;
using POS.Application.Modules.Inventory;
using POS.Application.Modules.Purchasing;
using POS.Application.Modules.Reports;
using POS.Application.Modules.Settings;
using POS.Application.Modules.Sales;
using POS.Domain.Identity;
using POS.Infrastructure.Cash;
using POS.Infrastructure.Catalog;
using POS.Infrastructure.Customers;
using POS.Infrastructure.Expenses;
using POS.Infrastructure.Inventory;
using POS.Infrastructure.Purchasing;
using POS.Infrastructure.Reports;
using POS.Infrastructure.Settings;
using POS.Infrastructure.Persistence;
using POS.Infrastructure.Sales;

namespace POS.UnitTests.Support;

/// <summary>The real application layer and repositories on an in-memory SQLite database, with a fake user and identity gateway.</summary>
public sealed class TestApp : IAsyncDisposable
{
    private readonly TestDatabase _database;
    private readonly ServiceProvider _provider;
    private readonly AsyncServiceScope _scope;

    private TestApp(TestDatabase database)
    {
        _database = database;
        User = new FakeCurrentUser(Permissions.All.ToArray());
        Gateway = new FakeIdentityGateway();
        Settings = new FakeInventorySettings();
        Printer = new FakePrinterTransport();

        var services = new ServiceCollection();
        services.AddApplication();
        services.AddScoped(_ => database.CreateContext());
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<PosDbContext>());
        services.AddScoped<ICatalogRepository, CatalogRepository>();
        services.AddSingleton<POS.Application.Modules.Catalog.Products.IProductImageStore, FakeProductImageStore>();
        services.AddScoped<POS.Application.Modules.Catalog.Lookups.Management.ILookupRepository, LookupRepository>();
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<POS.Application.Modules.Inventory.Counts.IStockCountRepository, StockCountRepository>();
        services.AddScoped<IPurchasingRepository, PurchasingRepository>();
        services.AddScoped<ICustomersRepository, CustomersRepository>();
        services.AddScoped<ICashRepository, CashRepository>();
        services.AddScoped<ISalesRepository, SalesRepository>();
        services.AddScoped<IExpensesRepository, ExpensesRepository>();
        services.AddScoped<IReportsRepository, ReportsRepository>();
        services.AddScoped<IBusinessSettingsRepository, BusinessSettingsRepository>();
        services.AddSingleton<IInventorySettings>(Settings);
        services.AddSingleton(Printer);
        services.AddSingleton<POS.Application.Modules.Printing.IPrinterTransport>(Printer);
        services.AddSingleton<POS.Application.Modules.Printing.IReceiptImageRenderer, FakeReceiptRenderer>();
        services.AddScoped<POS.Application.Modules.Printing.IKitchenPrinterRoutingService, POS.Infrastructure.Printing.KitchenPrinterRoutingService>();
        services.AddScoped<POS.Application.Modules.Branches.IBranchesSyncService, POS.Infrastructure.Branches.BranchesSyncService>();
        services.AddScoped<POS.Application.Modules.Leads.IDemoRequestRepository, POS.Infrastructure.Leads.DemoRequestRepository>();
        services.AddScoped<POS.Application.Modules.Dashboard.IDashboardReader, POS.Infrastructure.Dashboard.DashboardReader>();
        services.AddScoped<POS.Application.Modules.Restaurant.IExtendedPosService, POS.Infrastructure.Sales.ExtendedPosService>();
        services.AddSingleton<ICurrentUser>(User);
        services.AddSingleton<IIdentityGateway>(Gateway);

        _provider = services.BuildServiceProvider();
        _scope = _provider.CreateAsyncScope();
    }

    public FakeCurrentUser User { get; }

    public FakeIdentityGateway Gateway { get; }

    public FakeInventorySettings Settings { get; }

    public FakePrinterTransport Printer { get; }

    public ISender Sender => _scope.ServiceProvider.GetRequiredService<ISender>();

    public IServiceProvider Services => _scope.ServiceProvider;

    public PosDbContext Db => _scope.ServiceProvider.GetRequiredService<PosDbContext>();

    /// <summary>A separate context on the same database, to simulate another user working at the same time.</summary>
    public PosDbContext NewContext() => _database.CreateContext();

    public static async Task<TestApp> CreateAsync() => new(await TestDatabase.CreateAsync());

    public async ValueTask DisposeAsync()
    {
        await _scope.DisposeAsync();
        await _provider.DisposeAsync();
        await _database.DisposeAsync();
    }
}
