# General POS

General POS is an Arabic-first point-of-sale and store management system for sales, inventory, purchasing, customers, cash registers, and reporting. It supports Arabic (RTL) and English (LTR).

## Features

- Fast checkout, invoices, returns, and payment tracking
- Products, categories, warehouses, stock movements, and inventory counts
- Purchasing, suppliers, customer balances, expenses, cash registers, and shifts
- Role-based access control, audit history, dashboards, and exportable reports
- Responsive interface with Arabic and English localization

## Technology

- .NET 10 and ASP.NET Core Blazor Interactive Server
- Entity Framework Core with SQL Server
- Tailwind CSS

## Requirements

- .NET 10 SDK
- SQL Server, SQL Server Express, or LocalDB
- Node.js only when rebuilding the CSS

## Quick start

1. Configure a SQL Server connection using the `ConnectionStrings__PosDb` environment variable or local user secrets. For LocalDB, the default connection string is configured in `src/POS.Web/appsettings.json`.
2. Set an initial administrator password before the first run. The username defaults to `admin` and can be changed with `Seed__AdminUserName`.
3. Start the application:

   ```powershell
   $securePassword = Read-Host 'Initial administrator password' -AsSecureString
   $env:Seed__AdminPassword = [Net.NetworkCredential]::new('', $securePassword).Password
   dotnet run --project src/POS.Web
   Remove-Item Env:Seed__AdminPassword
   ```

Open the URL printed by `dotnet run`. On startup, the application applies pending migrations when `Database__MigrateOnStartup` is enabled, then creates reference data and built-in roles. The initial administrator is created only when `Seed__AdminPassword` is configured.

## Development

Rebuild the stylesheet after changing Tailwind classes:

```powershell
cd src/POS.Web
npm ci
npm run css:build
```

Run the unit and integration tests with:

```powershell
dotnet test tests/POS.UnitTests/POS.UnitTests.csproj
```

Browser-based end-to-end tests are in `e2e/` and must use a disposable test database.

## Deployment and security

Use [the production deployment guide](docs/production-deployment.md) and [the production settings example](docs/appsettings.Production.example.json) when preparing a host. Keep database credentials, administrator passwords, publish profiles, and other secrets in protected environment settings or a secret store; do not commit them to the repository.

The managed SaaS direction and its tenant-isolated deployment model are documented in [the SaaS architecture guide](docs/saas-architecture.md). To create a repeatable, tenant-specific production settings file and persistent storage directories, use `ops/New-TenantConfig.ps1`. It does not provision hosting or databases and never writes credentials; those are configured through the host's protected settings.

For production, provide a strong unique `Seed__AdminPassword`. Existing administrator passwords are not changed by seed configuration unless `Seed__ResetExistingAdminPassword=true` is explicitly enabled. Use that option for one startup only, then remove it.

Keep Data Protection keys in a persistent, access-restricted location. Losing the key ring invalidates existing authentication and antiforgery tokens.
