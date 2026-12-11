# Production deployment and operations

GeneralPOS is an ASP.NET Core 10 Blazor Web App using Interactive Server rendering, EF Core, SQL Server and local file storage for product images, logs, and ASP.NET Data Protection keys. It is not a static website: the host must keep the .NET process running and allow SignalR/WebSocket connections. The application has no container deployment definition today.

## Readiness status

The repository has SQL Server EF migrations, an idempotent SQL Server migration script, environment-based configuration, antiforgery, authorization policies, HTTPS redirection/HSTS outside Development, daily SQL Server backup code, and a Release publish path. These are deployment building blocks, not proof of a production deployment.

Before exposing a real installation, validate the migration on a disposable SQL Server instance matching the target version, configure persistent writable storage, provision a strong first administrator, configure HTTPS and trusted proxy addresses for the actual host, and test a backup restore. `/health/live` checks process health and `/health/ready` checks SQL connectivity; `/health` checks both. The endpoints report health only, and do not replace deployment-specific monitoring. The backup worker runs in-process and is not a distributed scheduler; run a single app instance if relying on the built-in scheduler. The SQL backup path must be available to both the SQL Server service and the app if the backup page is expected to list and apply retention to those files.

## Build and publish

Run from the repository root after installing the .NET 10 SDK and Node.js:

```powershell
Push-Location src/POS.Web
npm ci
npm run css:build
Pop-Location
dotnet test POS.sln -c Release
dotnet publish src/POS.Web/POS.Web.csproj -c Release -o .\publish
```

Copy the contents of `publish` to the host. The CSS is generated from `src/POS.Web/Styles/app.css` into `wwwroot/css/app.css`; regenerate it before publishing when styles or Razor classes change. The localized JSON files, font assets, and compiled static assets are included by the web project. Do not publish a development database or the workspace's `App_Data` contents as customer data.

## Configure the host

Use [appsettings.Production.example.json](appsettings.Production.example.json) as a starting point for the target host, replacing the example hostname and storage paths. The base settings use LocalDB and contain no production credentials. Supply the SQL connection string and administrator password through the hosting platform's protected environment-variable or secret settings. Do not put real passwords in source control, deployment scripts, command history, or a committed `appsettings.*.json` file.

For the planned isolated-per-customer SaaS model, use [the SaaS architecture guide](saas-architecture.md) and `ops/New-TenantConfig.ps1` to create a tenant-specific settings file and persistent folder layout. The script does not create databases or hosting resources; those steps depend on the selected provider.

| Variable | Production guidance |
| --- | --- |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__PosDb` | SQL Server connection string for the target database. Prefer a managed identity or integrated security where available. Require encryption; only set `TrustServerCertificate=True` when the deployment explicitly manages that risk. |
| `Database__MigrateOnStartup` | `true` for a single first deployment / single instance when the runtime identity is permitted to apply schema changes. For controlled releases, apply `database.sql` from the release first and set this to `false`. Do not let multiple replicas race migrations. |
| `Seed__AdminUserName` | Optional initial administrator name; defaults to `admin`. |
| `Seed__AdminPassword` | Supply a strong, unique secret through the deployment secret store. It creates the initial administrator if missing. Existing accounts are not reset unless the explicit reset switch is enabled. |
| `Seed__ResetExistingAdminPassword` | Normally `false`. Set to `true` for one startup alongside `Seed__AdminPassword` to reset the configured administrator, then remove the switch and secret immediately. Leaving it enabled resets the password on every startup. |
| `Seed__SampleData` | Keep `false` for real installations. |
| `DataProtection__KeysDirectory` | Stable, persistent, access-restricted folder. In a multi-instance deployment, share/protect keys across replicas. Losing these keys invalidates existing authentication cookies and antiforgery tokens. |
| `Logging__File__Directory` | Persistent writable folder with restricted access and sufficient disk space. Logs may contain operational and exception details. |
| `ProductImages__Directory` | Persistent writable folder; preserve it when deploying a new application version. |
| `ForwardedHeaders__KnownProxies__0` | Exact stable IP address of a trusted reverse proxy, when deployed behind one. Do not trust addresses supplied by clients. Add a separate indexed entry for each proxy. |
| `Backup__Directory` | SQL Server backup destination. Use a shared UNC path if the SQL Server and app run on different hosts and the UI must list/manage the files. Grant write access to the SQL Server service identity and list/delete access to the app identity. |
| `Backup__AutomaticEnabled` | `false` if using an external scheduler or more than one app replica. The in-process worker is intended for a single running instance. |

On startup, if enabled, EF migrations run before reference-data and role seeding. If migrations are pre-applied and `Database__MigrateOnStartup=false`, ensure the database is already initialized before starting the app. Reference data and built-in roles are seeded at application startup; the initial administrator is created only when `Seed__AdminPassword` is supplied. Existing passwords stay unchanged unless `Seed__ResetExistingAdminPassword=true` is explicitly set. Use that switch for one startup only, then remove it and the password from the deployment environment.

Product image, log, key, and backup directories need suitable permissions for the service identities. Do not grant broad write access to the whole publish directory. Prefer explicit external data directories and retain them between releases.

## Database setup and upgrades

For a controlled deployment, create an empty SQL Server database and apply the checked-in `database.sql` with an authorized deployment identity using SQL Server Management Studio or `sqlcmd`. It contains the EF migration history and applies migrations conditionally. Review the script and take a database backup before every upgrade, especially when the target database already has data. Then set `Database__MigrateOnStartup=false` for the application runtime identity.

Alternatively, allow one application instance to run migrations at startup with `Database__MigrateOnStartup=true`. This requires schema-change permissions and can delay startup. Back up first, deploy one instance, wait for successful startup, and then scale out. Do not run this mode concurrently on multiple replicas.

The runtime SQL identity should have only the permissions the application needs. If the chosen deployment strategy requires EF migrations at runtime, it will also need schema permissions; a separate deployment identity plus pre-applied migrations is preferable where practical. The repository does not currently provide a formally tested SQL Server permission script or a zero-downtime migration process.

For a new schema change, create and review an EF migration, regenerate `database.sql` from the current model, and test both startup migration and the SQL script against a disposable SQL Server database before release. `database.sql` is the SQL Server deployment artifact; the automated test suite uses SQLite and does not verify SQL Server-specific behavior.

## HTTPS, reverse proxies, and hosting

Terminate HTTPS at IIS or a trusted reverse proxy and configure the proxy to forward the original scheme and host. `UseHttpsRedirection` and HSTS are enabled outside Development. Forwarded-header middleware is configured for `X-Forwarded-For` and `X-Forwarded-Proto`; add the proxy's stable IP to `ForwardedHeaders:KnownProxies` (for example, `ForwardedHeaders__KnownProxies__0`) in the host configuration. ASP.NET Core keeps its loopback defaults; arbitrary clients are not trusted. Verify HTTPS redirects and generated links through the production proxy before launch. Restrict `/health/live`, `/health/ready`, and `/health` to the application's monitoring network if public health status is not desired.

For IIS, install the .NET 10 Hosting Bundle, publish the application, create an app pool with **No Managed Code**, point a site at the publish folder, and configure the application-pool identity with access only to the SQL database and required persistent folders. Enable WebSockets for the site. Keep TLS certificates and secrets in the host's protected configuration.

For any other host, confirm .NET 10 hosting support and WebSockets/SignalR support. Configure process supervision, HTTPS, log rotation/storage, firewall rules, and persistent file paths. This project currently has no Dockerfile, Kubernetes manifests, CI deployment pipeline, health-probe deployment configuration, or validated cloud-hosting recipe.

## Backup and recovery

The built-in backup executes SQL Server `BACKUP DATABASE` with compression and checksum. SQL Server writes the `.bak` file from the SQL Server machine, not the web process. The app enumerates and prunes files from its configured folder. For separate app and SQL hosts, configure a network share reachable to both service identities; a path on one machine's local disk will not work for both sides. The worker checks the business setting every five minutes, runs at the selected local hour, and works only while the app process is running. Do not treat this as a substitute for independently monitored off-host backups.

At minimum:

1. Keep database backups and the persistent `App_Data` data (or configured replacement folders) on separate protected storage.
2. Copy backups off the database host and monitor job failures and available disk space.
3. Preserve Data Protection keys and product-image files during application upgrades.
4. Test restoring a backup to a separate database on a regular schedule. Verify representative products, users, shifts, and invoices before considering recovery successful.

Example restore command for a deliberately selected test database (replace names and paths; `WITH REPLACE` overwrites the named target database):

```sql
RESTORE DATABASE [PosRestoreTest]
FROM DISK = N'\\backup-server\pos-backups\PosDb-YYYYMMDD-HHMMSS.bak'
WITH REPLACE, CHECKSUM;
```

Do not point this command at the live database unless performing an approved recovery. A database restore alone does not restore image files or Data Protection keys; recover those from their corresponding backups too.

## Troubleshooting checklist

- **Application fails to start:** check the SQL connection, migration history, runtime identity permissions, and whether the initial administrator secret is configured when an admin account is needed.
- **Schema errors after release:** stop rollout, restore/retain the pre-upgrade backup, inspect the failed migration and EF migration history, then test a corrected script against a copy before retrying.
- **Images disappear after deployment:** configure and preserve `ProductImages__Directory`; image files are stored outside SQL Server.
- **Users are logged out after restart:** preserve the configured Data Protection keys directory across restarts and releases.
- **No backup appears:** verify SQL Server can write the configured destination and the app identity can enumerate it. On split hosts, verify both can access the same UNC share. Review app logs and SQL Server permissions.
- **SignalR reconnects or the POS screen disconnects:** verify WebSockets, reverse-proxy idle timeouts, and sticky sessions for multi-instance deployments. The app's server-side circuit state is not a distributed session.
- **Arabic font or styles are missing:** rebuild Tailwind CSS before `dotnet publish`, then verify `wwwroot/css/app.css` and `wwwroot/fonts` were copied.
- **Proxy redirects to HTTP or loops:** check the proxy's forwarded scheme and the exact trusted proxy IP configured in `ForwardedHeaders:KnownProxies`.

## Operational limits to resolve before commercial rollout

- Configure health-check probes in the hosting platform and expose only the endpoints needed by the trusted monitoring network.
- Verify forwarded-header trust against the actual reverse-proxy addresses and topology.
- Move backups to an independently scheduled, monitored service for multi-instance hosting; reconcile SQL-host and app-host file management.
- Validate migrations, backup/restore, printer hardware, and target hosting on representative production infrastructure.
- Define a release/rollback procedure and a tested least-privilege SQL permission model.

