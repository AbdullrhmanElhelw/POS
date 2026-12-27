param(
    [Parameter(Mandatory = $false)]
    [string]$Customer = "Licensed Shop",

    [Parameter(Mandatory = $false)]
    [string]$MachineId = "*",

    [Parameter(Mandatory = $false)]
    [int]$Days = 0
)

$repoRoot = Split-Path -Parent $PSScriptRoot
$keyFile = Join-Path $PSScriptRoot "license-private.key"
$keyGenProj = Join-Path $repoRoot "tools\KeyGen\KeyGen.csproj"

if (-not (Test-Path $keyFile)) {
    Write-Error "Private key not found at $keyFile"
    exit 1
}

$argsList = @("run", "--project", $keyGenProj, "--", "--key", $keyFile, "--customer", $Customer, "--machine", $MachineId)
if ($Days -gt 0) {
    $argsList += @("--days", $Days.ToString())
}

& dotnet @argsList
