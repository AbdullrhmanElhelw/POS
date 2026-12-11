[CmdletBinding(SupportsShouldProcess = $true, ConfirmImpact = 'Medium')]
param(
    [Parameter(Mandatory = $true)]
    [string] $TenantId,

    [Parameter(Mandatory = $true)]
    [string] $HostName,

    [Parameter(Mandatory = $true)]
    [string] $DataRoot,

    [string] $OutputDirectory,

    [switch] $ApplyMigrationsOnStartup,

    [switch] $EnableAutomaticBackup,

    [switch] $Force
)

$ErrorActionPreference = 'Stop'

if ($TenantId -notmatch '^[a-z0-9](?:[a-z0-9-]{0,46}[a-z0-9])?$') {
    throw 'TenantId must be a lowercase URL-safe slug (letters, numbers, and internal hyphens only).'
}

$labelPattern = '^[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?$'
if ($HostName.Length -gt 253 -or ($HostName.Split('.') | Where-Object { $_ -notmatch $labelPattern })) {
    throw 'HostName must be a DNS hostname without a scheme, port, path, or wildcard.'
}

$resolvedDataRoot = [System.IO.Path]::GetFullPath($DataRoot)
$tenantDataRoot = [System.IO.Path]::GetFullPath((Join-Path $resolvedDataRoot $TenantId))
$resolvedOutputDirectory = if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    [System.IO.Path]::GetFullPath((Join-Path (Join-Path (Get-Location).Path 'tenant-config') $TenantId))
}
else {
    [System.IO.Path]::GetFullPath($OutputDirectory)
}

$configPath = Join-Path $resolvedOutputDirectory 'appsettings.Production.json'
if ((Test-Path -LiteralPath $configPath) -and -not $Force) {
    throw "Configuration already exists at '$configPath'. Use -Force only when you intend to replace it."
}

if (-not $PSCmdlet.ShouldProcess($tenantDataRoot, 'Create tenant storage directories and production configuration')) {
    return
}

$directories = @{
    Keys = Join-Path $tenantDataRoot 'keys'
    ProductImages = Join-Path $tenantDataRoot 'product-images'
    Logs = Join-Path $tenantDataRoot 'logs'
    Backups = Join-Path $tenantDataRoot 'backups'
}

foreach ($directory in $directories.Values) {
    $null = New-Item -ItemType Directory -Path $directory -Force
}

$configuration = [ordered]@{
    AllowedHosts = $HostName
    Database = [ordered]@{
        MigrateOnStartup = [bool]$ApplyMigrationsOnStartup
    }
    Seed = [ordered]@{
        SampleData = $false
    }
    DataProtection = [ordered]@{
        ApplicationName = "GeneralPOS:$TenantId"
        KeysDirectory = $directories.Keys
    }
    ProductImages = [ordered]@{
        Directory = $directories.ProductImages
    }
    Logging = [ordered]@{
        File = [ordered]@{
            Directory = $directories.Logs
            RetentionDays = 30
        }
        LogLevel = [ordered]@{
            Default = 'Warning'
            'Microsoft.AspNetCore' = 'Warning'
        }
    }
    Backup = [ordered]@{
        Directory = $directories.Backups
        RetentionCount = 14
        AutomaticEnabled = [bool]$EnableAutomaticBackup
        DailyAtHour = 2
    }
}

$null = New-Item -ItemType Directory -Path $resolvedOutputDirectory -Force
$json = $configuration | ConvertTo-Json -Depth 8
Set-Content -LiteralPath $configPath -Value $json -Encoding utf8

[pscustomobject]@{
    TenantId = $TenantId
    HostName = $HostName
    Configuration = $configPath
    DataRoot = $tenantDataRoot
    RequiresProtectedHostSettings = @(
        'ConnectionStrings__PosDb',
        'Seed__AdminPassword'
    )
    OptionalProtectedHostSettings = @(
        'Seed__AdminUserName'
    )
}
