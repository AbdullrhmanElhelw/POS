# SaaS architecture

## Product direction

General POS will be offered as a managed service with an isolated installation for each customer. Each tenant receives its own application deployment, SQL Server database, product-image storage, and ASP.NET Core Data Protection key ring. The shared service manages tenant lifecycle and releases; it does not query tenant sales data.

This is an operations-first SaaS model. It keeps the current single-business application boundary and avoids introducing tenant filters across every table and query. Its trade-off is higher infrastructure and release-management cost per customer than a shared application/database model.

## System boundaries

### Control plane

A separate operator-only service will eventually own a small registry containing:

- Tenant ID, display name, verified hostname, lifecycle state, release version, and region
- References to protected secret-store entries and deployment resources; never raw passwords or connection strings
- Provisioning, upgrade, backup, restore, suspension, and deprovisioning status with an audit trail
- Plan and billing references when commercial subscription management is introduced

The control plane must not expose one tenant's POS data to another tenant or to ordinary tenant users. Operator access should be strongly authenticated, least-privileged, and audited.

### Tenant installation

Each installation continues to run the existing General POS app against one database. Its connection string, initial admin secret, hostname, and persistent storage paths are provided through that tenant's protected host configuration. No tenant ID is added to the POS tables in this model.

Give every installation a distinct `DataProtection:ApplicationName` as well as a separate persistent key directory. This prevents a copied key ring from making cookies valid across separate customer deployments.

## Tenant lifecycle

1. **Provision:** reserve a tenant ID and hostname; create the database, app deployment, persistent directories, secret references, DNS/TLS configuration, and monitoring entry.
2. **Initialize:** apply the reviewed SQL migration artifact, seed reference data and roles, provision the first administrator, and verify `/health/ready`.
3. **Activate:** send the customer a one-time setup/sign-in path. Never email or retain a shared default password.
4. **Operate:** monitor app health, capacity, backup completion, storage, and WebSocket connectivity per tenant.
5. **Upgrade:** test a release against a disposable database, back up a tenant, deploy in a controlled ring, verify health, then continue rollout. Keep a documented restore/rollback procedure.
6. **Suspend or offboard:** disable access through the app/host and follow a documented data-retention/export/deletion policy. Confirm backup retention before deleting resources.

Use explicit lifecycle states such as `Pending`, `Provisioning`, `Active`, `Suspended`, `Offboarding`, and `Deleted`; make provisioning operations idempotent and record every state transition.

## Initial deployment foundation

[`../ops/New-TenantConfig.ps1`](../ops/New-TenantConfig.ps1) creates a repeatable, tenant-specific production configuration and persistent directory layout. For example:

```powershell
.\ops\New-TenantConfig.ps1 `
  -TenantId north-shop `
  -HostName north-shop.example.com `
  -DataRoot 'D:\GeneralPOSData' `
  -OutputDirectory '.\tenant-config\north-shop'
```

Review the generated `appsettings.Production.json`, copy it to the tenant's deployment, and grant the application identity access only to that tenant's data directories. Supply `ConnectionStrings__PosDb` and `Seed__AdminPassword` using that tenant's protected host settings. The script defaults to pre-applied database migrations and disabled automatic backups; enable either behavior only when the database/hosting topology supports it.

The script deliberately does not create SQL databases, provision IIS/cloud resources, store credentials, or deploy the app. Those provider-specific operations should be added only after the production host and secret manager are selected.

Run the app with `ASPNETCORE_ENVIRONMENT=Production`, supply `ConnectionStrings__PosDb` and `Seed__AdminPassword` from the host's protected secret settings, and keep `Seed__ResetExistingAdminPassword` disabled except for an explicitly authorized one-time reset. Configure file-system permissions for the app identity and configure backups to be copied off-host.

## Build sequence

1. Confirm the hosting provider, deployment mechanism, DNS/TLS model, SQL Server service, and secret manager.
2. Provision one pilot tenant through a reviewed, repeatable runbook; validate migrations, login, printer behavior, health checks, and off-host backup restoration.
3. Automate create/update/suspend/offboard operations and versioned release rollout for that provider.
4. Add the operator control-plane registry and audit trail, storing resource/secret references only.
5. Add subscription plans, billing integration, customer self-service, and support workflows after pricing and cancellation/data-retention rules are decided.
6. Reassess resource sharing only when customer count and operating cost justify its additional isolation and migration complexity.

Do not market the current repository as a completed SaaS platform until provisioning, customer lifecycle operations, monitoring, recovery, and subscription/support processes are live and tested.
