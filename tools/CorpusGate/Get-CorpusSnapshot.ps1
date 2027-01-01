#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Extracts the pinned Base Application snapshot of the Business Central source corpus into a folder.

.DESCRIPTION
    Reads corpus.json next to this script (repository, commit, folder). With -CorpusRepo pointing at a local clone
    that holds the commit, the folder is archived from that clone. Without one, the commit alone is fetched shallowly
    into <Destination>/.repo, so no full clone of the corpus is needed. A snapshot.json marker in the destination
    records the extracted commit; the script returns at once when it matches. Nothing is written into this repository.

.PARAMETER Destination
    Folder that receives the snapshot as <Destination>/<folder from corpus.json>.

.PARAMETER CorpusRepo
    Optional local clone of the corpus repository (saves the shallow fetch).

.PARAMETER Commit
    Overrides the pinned commit, for a one-off comparison on another snapshot.

.PARAMETER RepoCache
    Where the shallow fetch lands when no -CorpusRepo is given; defaults to <Destination>/.repo.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string]$Destination,
    [string]$CorpusRepo,
    [string]$Commit,
    [string]$RepoCache
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false

$pin = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'corpus.json') | ConvertFrom-Json
if (-not $Commit) { $Commit = $pin.commit }
# git archive resolves a relative output path against the repository, not against this folder.
$Destination = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destination)
$target = Join-Path $Destination $pin.folder
$marker = Join-Path $Destination 'snapshot.json'

if ((Test-Path -LiteralPath $marker) -and (Test-Path -LiteralPath $target)) {
    $current = Get-Content -Raw -LiteralPath $marker | ConvertFrom-Json
    if ($current.commit -eq $Commit) {
        Write-Host "Snapshot $Commit is present in $target"
        return
    }
}

New-Item -ItemType Directory -Force -Path $Destination | Out-Null
# The marker goes first: an extraction that stops halfway must not leave a marker next to a partial snapshot.
if (Test-Path -LiteralPath $marker) { Remove-Item -LiteralPath $marker }
if (Test-Path -LiteralPath $target) { Remove-Item -LiteralPath $target -Recurse -Force }

if ($CorpusRepo) {
    $repo = $CorpusRepo
    git -C $repo cat-file -e "$Commit^{commit}" 2>$null
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Commit $Commit is not in $repo; fetching it"
        git -C $repo fetch --quiet origin $Commit
        if ($LASTEXITCODE -ne 0) { throw "git fetch of $Commit into $repo failed" }
    }
} else {
    $repo = if ($RepoCache) { $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($RepoCache) } else { Join-Path $Destination '.repo' }
    if (-not (Test-Path -LiteralPath (Join-Path $repo '.git'))) {
        git init --quiet $repo
        git -C $repo remote add origin $pin.repository
    }
    git -C $repo fetch --quiet --depth 1 origin $Commit
    if ($LASTEXITCODE -ne 0) { throw "git fetch --depth 1 of $Commit from $($pin.repository) failed" }
}

$zip = Join-Path $Destination 'snapshot.zip'
git -C $repo archive --format=zip "--output=$zip" $Commit $pin.folder
if ($LASTEXITCODE -ne 0) { throw "git archive of '$($pin.folder)' at $Commit failed" }
Expand-Archive -LiteralPath $zip -DestinationPath $Destination -Force
Remove-Item -LiteralPath $zip
$count = (Get-ChildItem -LiteralPath $target -Recurse -Filter '*.al' | Measure-Object).Count
[ordered]@{ commit = $Commit; folder = $pin.folder; files = $count } | ConvertTo-Json | Set-Content -LiteralPath $marker
Write-Host "Snapshot $Commit extracted to $target ($count .al files)"
