#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Checks the pinned W1 Base Application of microsoft/BCApps out into a folder.

.DESCRIPTION
    Reads pin.json next to this script (repository, commit, folder). The destination becomes a sparse, blobless,
    depth-one checkout of that one commit that holds only the pinned folder, so no clone of BCApps is needed and
    nothing of it is written into this repository. With -LocalRepo pointing at a clone that holds the commit, the
    folder is archived from that clone instead. A snapshot.json marker in the destination records the commit; the
    script returns at once when it matches.

.PARAMETER Destination
    Folder that receives the source as <Destination>/<folder from pin.json>.

.PARAMETER LocalRepo
    Optional local clone of microsoft/BCApps (saves the fetch; the commit is fetched into it when missing).

.PARAMETER Commit
    Overrides the pinned commit, for a one-off comparison on another commit. A full 40-character hash: GitHub
    refuses to serve an abbreviated one.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string]$Destination,
    [string]$LocalRepo,
    [string]$Commit
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false

$pin = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'pin.json') | ConvertFrom-Json
if (-not $Commit) { $Commit = $pin.commit }
# git resolves a relative path against its repository, not against this folder.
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
# The marker goes first: a checkout that stops halfway must not leave a marker next to a partial snapshot.
if (Test-Path -LiteralPath $marker) { Remove-Item -LiteralPath $marker }
if (Test-Path -LiteralPath $target) { Remove-Item -LiteralPath $target -Recurse -Force }

if ($LocalRepo) {
    git -C $LocalRepo cat-file -e "$Commit^{commit}" 2>$null
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Commit $Commit is not in $LocalRepo; fetching it"
        git -C $LocalRepo fetch --quiet origin $Commit
        if ($LASTEXITCODE -ne 0) { throw "git fetch of $Commit into $LocalRepo failed" }
    }
    $zip = Join-Path $Destination 'snapshot.zip'
    git -C $LocalRepo archive --format=zip "--output=$zip" $Commit $pin.folder
    if ($LASTEXITCODE -ne 0) { throw "git archive of '$($pin.folder)' at $Commit failed" }
    Expand-Archive -LiteralPath $zip -DestinationPath $Destination -Force
    Remove-Item -LiteralPath $zip
} else {
    # A sparse cone of one folder on a blobless, depth-one fetch: the checkout pulls only the blobs of that folder.
    if (-not (Test-Path -LiteralPath (Join-Path $Destination '.git'))) {
        git init --quiet $Destination
        git -C $Destination remote add origin $pin.repository
        git -C $Destination sparse-checkout init --cone
    }
    git -C $Destination sparse-checkout set $pin.folder
    git -C $Destination fetch --quiet --depth 1 --filter=blob:none origin $Commit
    if ($LASTEXITCODE -ne 0) { throw "git fetch --depth 1 of $Commit from $($pin.repository) failed" }
    # --force: the pinned folder was just removed from the working tree, and a plain checkout keeps such deletions.
    git -C $Destination checkout --quiet --force --detach FETCH_HEAD
    if ($LASTEXITCODE -ne 0) { throw "git checkout of $Commit failed" }
}

$count = (Get-ChildItem -LiteralPath $target -Recurse -Filter '*.al' | Measure-Object).Count
[ordered]@{ commit = $Commit; folder = $pin.folder; files = $count } | ConvertTo-Json | Set-Content -LiteralPath $marker
Write-Host "Snapshot $Commit checked out to $target ($count .al files)"
