#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Runs ALCops analyzers over the W1 Base Application of microsoft/BCApps at the latest shipped release and writes
    one line per diagnostic.

.DESCRIPTION
    Resolves the release (Resolve-BcAppsRelease.ps1) once per cache and keeps it in <CacheRoot>/current.json until
    -Refresh or until it is older than -MaxAgeDays, so that the before and after runs of one change read the same
    source and symbols. Prepares the checkout and the symbols under -CacheRoot (Get-BcAppsSnapshot.ps1,
    Get-BcAppsSymbols.ps1), builds the BcAppsScan tool in Release and runs `BcAppsScan run`, which stamps the result
    with the release so that `BcAppsScan diff` refuses two releases. Run it once with the analyzer assemblies built
    from main and once with those built from the branch, then compare the two result files with `BcAppsScan diff`.

.PARAMETER Analyzers
    One or more analyzer assemblies: ALCops.<Cop>.dll from a Release net10.0 build.

.PARAMETER Ids
    Diagnostic IDs to report, or 'all' for every diagnostic the assemblies own.

.PARAMETER Out
    Result file.

.PARAMETER CacheRoot
    Where the resolved release, its checkout and its symbols live, one folder per release. Defaults to the user's
    local application data (Windows) or ~/.cache (elsewhere); never inside the repository.

.PARAMETER Refresh
    Resolve the latest shipped release again, even when the cache holds a recent one. Do this between changes,
    never between the before and the after run of one change.

.PARAMETER MaxAgeDays
    A cached release older than this is resolved again; 7 by default.

.PARAMETER Release
    Scan this major.minor instead of the cached release, for a one-off comparison; the cache's current release is
    left alone, so pass it to both runs of the comparison.

.PARAMETER Commit
    Scan this full commit hash instead of the resolved one; the cache's current release is left alone.

.PARAMETER LocalRepo
    Optional local clone of microsoft/BCApps (saves the fetch).

.PARAMETER Errors
    Print the first compiler errors of the source (useful only when the symbols look wrong).

.EXAMPLE
    pwsh tools/BcAppsScan/Invoke-BcAppsScan.ps1 -Analyzers src/ALCops.PlatformCop/bin/Release/net10.0/ALCops.PlatformCop.dll -Ids PC0040,PC0041 -Out after.txt
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string[]]$Analyzers,
    [Parameter(Mandatory)] [string[]]$Ids,
    [Parameter(Mandatory)] [string]$Out,
    [string]$CacheRoot,
    [switch]$Refresh,
    [int]$MaxAgeDays = 7,
    [string]$Release,
    [string]$Commit,
    [string]$LocalRepo,
    [switch]$Errors
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false

if (-not $CacheRoot) {
    $CacheRoot = if ($IsWindows) { Join-Path $env:LOCALAPPDATA 'ALCops/bcapps-scan' } else { Join-Path $HOME '.cache/alcops/bcapps-scan' }
}
$CacheRoot = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($CacheRoot)
New-Item -ItemType Directory -Force -Path $CacheRoot | Out-Null
# `pwsh -File` hands a comma-separated argument over as one string: split lists on both separators.
$Analyzers = @($Analyzers | ForEach-Object { $_ -split '[,;]' } | Where-Object { $_ })
$Ids = @($Ids | ForEach-Object { $_ -split '[,;]' } | Where-Object { $_ })

$resolver = Join-Path $PSScriptRoot 'Resolve-BcAppsRelease.ps1'
if ($Release -or $Commit) {
    # A one-off release never becomes the cache's current one: both runs of that comparison have to name it.
    $resolvedFile = Join-Path $CacheRoot "resolved-$([guid]::NewGuid().ToString('N')).json"
    $overrides = @{}
    if ($Release) { $overrides.Release = $Release }
    if ($Commit) { $overrides.Commit = $Commit }
    & $resolver -Out $resolvedFile @overrides
} else {
    $resolvedFile = Join-Path $CacheRoot 'current.json'
    $stale = $Refresh -or -not (Test-Path -LiteralPath $resolvedFile)
    if (-not $stale) {
        $age = (Get-Date) - (Get-Item -LiteralPath $resolvedFile).LastWriteTime
        $stale = $age.TotalDays -gt $MaxAgeDays
    }
    if ($stale) {
        & $resolver -Out $resolvedFile
    } else {
        $cached = Get-Content -Raw -LiteralPath $resolvedFile | ConvertFrom-Json
        # ConvertFrom-Json turns the ISO timestamp into a DateTime; format it instead of slicing the string.
        Write-Host "Using release $($cached.release) resolved on $(([datetime]$cached.resolvedAt).ToString('yyyy-MM-dd')) ($($cached.label)); pass -Refresh to resolve again"
    }
}
$resolved = Get-Content -Raw -LiteralPath $resolvedFile | ConvertFrom-Json

# One checkout and one symbol folder per release label, so that a release change never resolves another release's files.
$snapshotFolder = Join-Path $CacheRoot "snapshot/$($resolved.label)"
$symbolsFolder = Join-Path $CacheRoot "symbols/$($resolved.label)"
$snapshotArguments = @{ Resolved = $resolvedFile; Destination = $snapshotFolder }
if ($LocalRepo) { $snapshotArguments.LocalRepo = $LocalRepo }
& (Join-Path $PSScriptRoot 'Get-BcAppsSnapshot.ps1') @snapshotArguments
& (Join-Path $PSScriptRoot 'Get-BcAppsSymbols.ps1') -Resolved $resolvedFile -Destination $symbolsFolder
if ($Release -or $Commit) { Remove-Item -LiteralPath $resolvedFile }

dotnet build (Join-Path $PSScriptRoot 'BcAppsScan.csproj') -c Release --nologo -v quiet
if ($LASTEXITCODE -ne 0) { throw 'building BcAppsScan failed' }

$tool = Join-Path $PSScriptRoot 'bin/Release/net10.0/BcAppsScan.dll'
$arguments = @(
    'run'
    '--source'; Join-Path $snapshotFolder $resolved.folder
    '--symbols'; $symbolsFolder
    '--analyzers'; ($Analyzers | ForEach-Object { (Resolve-Path -LiteralPath $_).Path }) -join ';'
    '--ids'; $Ids -join ','
    '--out'; $Out
    '--pin'; $resolved.label
)
if ($Errors) { $arguments += '--errors' }
dotnet $tool @arguments
exit $LASTEXITCODE
