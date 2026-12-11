# Security and access review

Reviewed the existing ASP.NET Core 10 / Blazor Server application against the production-readiness request. No database schema changes or business-data mutations were made.

## Changes made

- The startup seeder provisions a new Admin user only when `Seed:AdminPassword` is configured. `Seed:AdminUserName` defaults to `admin`; existing accounts are reset only with the explicit `Seed:ResetExistingAdminPassword` switch. Passwords belong in a deployment secret store or ASP.NET Core user secrets, never in tracked settings.
- Added a project UserSecretsId so local development can keep the initial administrator secret out of tracked settings.
- In Development, Data Protection keys now default to the stable per-user `%LOCALAPPDATA%/GeneralPOS/DataProtection-Keys` directory, independent of the current working directory/build output. An explicit `DataProtection:KeysDirectory` still overrides it; non-Development retains the content-root `App_Data/keys` default and should be configured to a stable persistent protected location by deployment.
- Restored antiforgery validation for logout. The signed-in layout now emits the antiforgery token and `/account/logout` validates it and requires authentication.
- Preserved the full-access invariant for the built-in Admin role. Permission edits must keep every known permission, role-name matching is case-insensitive, and the built-in roles cannot be deleted through case variants.
- Prevented a signed-in Admin from demoting their own account to another role, which could remove their recovery access.
- Added Arabic and English messages for the new self-demotion outcome.

## Existing protections reviewed

- ASP.NET Core Identity password validation and account lockout after five failed attempts.
- Authorization policies per permission plus command-pipeline authorization checks.
- Permission-aware routes and navigation, with server-side checks on data commands and export/media endpoints.
- Upload size limits and an allowlist of image MIME types/extensions for product and business images.
- Local-only return URL checks on login and culture switching.
- Security-stamp validation on each request so role, permission, and deactivation changes invalidate existing cookies.

## Verification

- `dotnet test tests/POS.UnitTests/POS.UnitTests.csproj --no-restore --verbosity quiet`: 264 passed, 0 failed.
- Web project compile to a temporary output directory: succeeded with 0 warnings and 0 errors. The normal output directory was locked by two running application processes during this check; no running process was stopped.
- Arabic/English locale catalogs: 1,052 keys each, identical key sets.
- No committed administrator password remains in `src/POS.Web/appsettings.json`.

## Remaining deployment work

- Set `Seed__AdminPassword` to a strong unique secret before first administrator provisioning. To reset an existing account, use `Seed__ResetExistingAdminPassword=true` for one startup only, then remove that switch and the secret. With no password, startup proceeds and creates roles but intentionally creates no administrator.
- Ensure deployment configuration supplies a persistent, access-restricted Data Protection key directory and production database/backup paths. Review proxy and TLS settings for the target hosting environment.
- Existing browsers may need one sign-in after the key-ring location changes because tokens created under a different ring cannot be decrypted; later local restarts use the persistent LocalApplicationData ring.
- Perform an end-to-end browser test of the changed logout antiforgery flow against a freshly built server; this review compiled the web project but did not exercise that flow in a live HTTP session.
