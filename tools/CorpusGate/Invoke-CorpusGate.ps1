#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Runs ALCops analyzers over the pinned Base Application snapshot and writes one line per diagnostic.

.DESCRIPTION
    Prepares the snapshot and the symbols under -CacheRoot (Get-CorpusSnapshot.ps1, Get-CorpusSymbols.ps1), builds
    the CorpusGate tool in Release and runs `CorpusGate run`. Run it once with the analyzer assemblies built from
    main and once with those built from the branch, then compare the two result files with `CorpusGate diff`.

.PARAMETER Analyzers
    One or more analyzer assemblies: ALCops.<Cop>.dll from a Release net10.0 build.

.PARAMETER Ids
    Diagnostic IDs to report, or 'all' for every diagnostic the assemblies own.

.PARAMETER Out
    Result file.

.PARAMETER CacheRoot
    Where the snapshot, the symbols and the fetched corpus commit live, one folder per pin. Defaults to the user's
    local application data (Windows) or ~/.cache (elsewhere); never inside the repository.

.PARAMETER CorpusRepo
    Optional local clone of the corpus repository.

.PARAMETER Errors
    Print the first compiler errors of the snapshot (useful only when the symbols look wrong).

.EXAMPLE
    pwsh tools/CorpusGate/Invoke-CorpusGate.ps1 -Analyzers src/ALCops.PlatformCop/bin/Release/net10.0/ALCops.PlatformCop.dll -Ids PC0040,PC0041 -Out after.txt
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string[]]$Analyzers,
    [Parameter(Mandatory)] [string[]]$Ids,
    [Parameter(Mandatory)] [string]$Out,
    [string]$CacheRoot,
    [string]$CorpusRepo,
    [switch]$Errors
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false

if (-not $CacheRoot) {
    $CacheRoot = if ($IsWindows) { Join-Path $env:LOCALAPPDATA 'ALCops/corpus-gate' } else { Join-Path $HOME '.cache/alcops/corpus-gate' }
}
$CacheRoot = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($CacheRoot)
$pin = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'corpus.json') | ConvertFrom-Json
# `pwsh -File` hands a comma-separated argument over as one string: split lists on both separators.
$Analyzers = @($Analyzers | ForEach-Object { $_ -split '[,;]' } | Where-Object { $_ })
$Ids = @($Ids | ForEach-Object { $_ -split '[,;]' } | Where-Object { $_ })

# One snapshot and one symbol folder per pin, so that a pin change never resolves the other pin's files.
$snapshotFolder = Join-Path $CacheRoot "snapshot/$($pin.label)"
$symbolsFolder = Join-Path $CacheRoot "symbols/$($pin.label)"
$snapshotArguments = @{ Destination = $snapshotFolder; RepoCache = Join-Path $CacheRoot 'corpus-repo' }
if ($CorpusRepo) { $snapshotArguments.CorpusRepo = $CorpusRepo }
& (Join-Path $PSScriptRoot 'Get-CorpusSnapshot.ps1') @snapshotArguments
& (Join-Path $PSScriptRoot 'Get-CorpusSymbols.ps1') -Destination $symbolsFolder

dotnet build (Join-Path $PSScriptRoot 'CorpusGate.csproj') -c Release --nologo -v quiet
if ($LASTEXITCODE -ne 0) { throw 'building CorpusGate failed' }

$tool = Join-Path $PSScriptRoot 'bin/Release/net10.0/CorpusGate.dll'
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
