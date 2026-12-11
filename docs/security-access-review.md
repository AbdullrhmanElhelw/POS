# Security and access review

Reviewed the existing ASP.NET Core 10 / Blazor Server application against the production-readiness request. No database schema changes or business-data mutations were made.

## Changes made

- Removed the committed default administrator password. The startup seeder still creates built-in roles but provisions a new Admin user only when `Seed:AdminPassword` is explicitly configured. `Seed:AdminUserName` defaults to `admin`; an existing account is never reset by changing configuration. The administrator password must be provided through an environment variable (`Seed__AdminPassword`) or ASP.NET Core user secrets for local development.
- Added a project UserSecretsId so local development can keep the initial administrator secret out of tracked settings.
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

- Set `Seed__AdminPassword` to a strong unique secret before the first migration-enabled startup, or provision the first administrator through a separate controlled mechanism. With no value, startup proceeds and creates roles but intentionally creates no administrator.
- Ensure deployment configuration supplies a persistent, access-restricted Data Protection key directory and production database/backup paths. Review proxy and TLS settings for the target hosting environment.
- Perform an end-to-end browser test of the changed logout antiforgery flow against a freshly built server; this review compiled the web project but did not exercise that flow in a live HTTP session.
