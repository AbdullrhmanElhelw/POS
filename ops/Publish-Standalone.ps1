param(
    [Parameter(Mandatory = $false)]
    [string]$OutputDirectory = ".\publish\GeneralPOS-Standalone"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$webProj = Join-Path $repoRoot "src\POS.Web\POS.Web.csproj"
$targetDir = if ([System.IO.Path]::IsPathRooted($OutputDirectory)) { $OutputDirectory } else { Join-Path $repoRoot $OutputDirectory }

Write-Host "Building CSS..."
& npm.cmd --prefix (Join-Path $repoRoot "src\POS.Web") run css:build
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "Publishing standalone win-x64 single-file binary to $targetDir ..."
& dotnet publish $webProj `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    -p:PublishReadyToRun=true `
    -p:DebugType=none `
    -p:DebugSymbols=false `
    -o $targetDir

if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$startBat = @"
@echo off
chcp 65001 >nul
echo Starting General POS by Abdullrhman Elhelw on http://localhost:5000 ...
sqllocaldb start mssqllocaldb >nul 2>&1
start "" /min cmd /c "timeout /t 4 /nobreak >nul && start "" "http://localhost:5000""
POS.Web.exe --urls "http://0.0.0.0:5000"
pause
"@
$utf8NoBom = New-Object System.Text.UTF8Encoding($false)
[System.IO.File]::WriteAllText((Join-Path $targetDir "Start-POS.bat"), $startBat, $utf8NoBom)

$standaloneSettingsPath = Join-Path $targetDir "appsettings.json"
if (Test-Path $standaloneSettingsPath) {
    $cfg = Get-Content $standaloneSettingsPath -Raw | ConvertFrom-Json
    $cfg.ConnectionStrings.PosDb = "Server=(localdb)\mssqllocaldb;Database=GeneralPosDb;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;"
    $cfg.Seed.ResetExistingAdminPassword = $false
    $cfg.Licensing.Enforce = $false
    [System.IO.File]::WriteAllText($standaloneSettingsPath, ($cfg | ConvertTo-Json -Depth 10), $utf8NoBom)
}

Write-Host "Standalone package ready at: $targetDir"
