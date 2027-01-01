#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Runs ALCops analyzers over the pinned Base Application snapshot and writes one line per diagnostic.

.DESCRIPTION
    Prepares the snapshot and the symbols under -CacheRoot (Get-BcAppsSnapshot.ps1, Get-BcAppsSymbols.ps1), builds
    the BcAppsScan tool in Release and runs `BcAppsScan run`. Run it once with the analyzer assemblies built from
    main and once with those built from the branch, then compare the two result files with `BcAppsScan diff`.

.PARAMETER Analyzers
    One or more analyzer assemblies: ALCops.<Cop>.dll from a Release net10.0 build.

.PARAMETER Ids
    Diagnostic IDs to report, or 'all' for every diagnostic the assemblies own.

.PARAMETER Out
    Result file.

.PARAMETER CacheRoot
    Where the snapshot, the symbols and the fetched corpus commit live, one folder per pin. Defaults to the user's
    local application data (Windows) or ~/.cache (elsewhere); never inside the repository.

.PARAMETER LocalRepo
    Optional local clone of the corpus repository.

.PARAMETER Errors
    Print the first compiler errors of the snapshot (useful only when the symbols look wrong).

.EXAMPLE
    pwsh tools/BcAppsScan/Invoke-BcAppsScan.ps1 -Analyzers src/ALCops.PlatformCop/bin/Release/net10.0/ALCops.PlatformCop.dll -Ids PC0040,PC0041 -Out after.txt
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string[]]$Analyzers,
    [Parameter(Mandatory)] [string[]]$Ids,
    [Parameter(Mandatory)] [string]$Out,
    [string]$CacheRoot,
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
$pin = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'pin.json') | ConvertFrom-Json
# `pwsh -File` hands a comma-separated argument over as one string: split lists on both separators.
$Analyzers = @($Analyzers | ForEach-Object { $_ -split '[,;]' } | Where-Object { $_ })
$Ids = @($Ids | ForEach-Object { $_ -split '[,;]' } | Where-Object { $_ })

# One snapshot and one symbol folder per pin, so that a pin change never resolves the other pin's files.
$snapshotFolder = Join-Path $CacheRoot "snapshot/$($pin.label)"
$symbolsFolder = Join-Path $CacheRoot "symbols/$($pin.label)"
$snapshotArguments = @{ Destination = $snapshotFolder; RepoCache = Join-Path $CacheRoot 'repo' }
if ($LocalRepo) { $snapshotArguments.LocalRepo = $LocalRepo }
& (Join-Path $PSScriptRoot 'Get-BcAppsSnapshot.ps1') @snapshotArguments
& (Join-Path $PSScriptRoot 'Get-BcAppsSymbols.ps1') -Destination $symbolsFolder

dotnet build (Join-Path $PSScriptRoot 'BcAppsScan.csproj') -c Release --nologo -v quiet
if ($LASTEXITCODE -ne 0) { throw 'building BcAppsScan failed' }

$tool = Join-Path $PSScriptRoot 'bin/Release/net10.0/BcAppsScan.dll'
$arguments = @(
    'run'
    '--source'; Join-Path $snapshotFolder $pin.folder
    '--symbols'; $symbolsFolder
    '--analyzers'; ($Analyzers | ForEach-Object { (Resolve-Path -LiteralPath $_).Path }) -join ';'
    '--ids'; $Ids -join ','
    '--out'; $Out
)
if ($Errors) { $arguments += '--errors' }
dotnet $tool @arguments
exit $LASTEXITCODE
