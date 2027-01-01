#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Resolves which W1 Base Application the BCApps scan reads: the latest shipped minor, its release branch, the
    commit on it that matches a shipped build, and that minor's symbol packages.

.DESCRIPTION
    Reads source.json next to this script. The latest shipped minor is the highest major.minor for which Microsoft's
    public symbol feed carries a System Application package and microsoft/BCApps has the release branch: symbols
    appear on the feed when a minor ships, so a release branch that exists before its first build is skipped. The
    commit is the newest one on that branch whose message names a BCArtifact version, the shipped build the tree
    matches at that point; when none is among the last commits, the tip of the branch is used. The result is
    written as JSON for Get-BcAppsSnapshot.ps1 and Get-BcAppsSymbols.ps1.

.PARAMETER Out
    File that receives the resolved release as JSON.

.PARAMETER Release
    A major.minor to resolve instead of the latest shipped one, for a one-off comparison; its branch and its
    symbols must exist.

.PARAMETER Commit
    A full 40-character commit hash to use instead of the resolved one; it has to be reachable from the repository.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string]$Out,
    [string]$Release,
    [string]$Commit
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false

$source = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'source.json') | ConvertFrom-Json
$Out = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Out)

$index = Invoke-RestMethod -Uri $source.symbolFeed
$baseAddress = ($index.resources | Where-Object { $_.'@type' -like 'PackageBaseAddress/*' } | Select-Object -First 1).'@id'
if (-not $baseAddress) { throw "the feed $($source.symbolFeed) has no PackageBaseAddress resource" }

function Get-PackageVersions([string]$Id) {
    # The flat container wants the lower-case id; versions come back newest last.
    $url = "$($baseAddress.TrimEnd('/'))/$($Id.ToLowerInvariant())/index.json"
    @((Invoke-RestMethod -Uri $url).versions | ForEach-Object { [version]$_ } | Sort-Object -Descending)
}

# The release: the highest minor that has symbols and a release branch.
$releasePackages = @($source.symbols.release)
$minors = @(Get-PackageVersions $releasePackages[0] | ForEach-Object { "$($_.Major).$($_.Minor)" } | Select-Object -Unique)
if ($Release) {
    if ($minors -notcontains $Release) { throw "the feed has no $($releasePackages[0]) package for release $Release" }
    $minors = @($Release)
}
$branches = @(git ls-remote --heads $source.repository 'refs/heads/releases/*' | ForEach-Object { ($_ -split '\s+')[1] -replace '^refs/heads/', '' })
if ($LASTEXITCODE -ne 0) { throw "git ls-remote of $($source.repository) failed" }
$release = $null
$branch = $null
foreach ($candidate in $minors) {
    $major, $minor = $candidate -split '\.'
    $candidateBranch = $source.branchPattern.Replace('{major}', $major).Replace('{minor}', $minor)
    if ($branches -contains $candidateBranch) {
        $release = $candidate
        $branch = $candidateBranch
        break
    }
    Write-Host "Release $candidate has symbols but no branch $candidateBranch; skipping it"
}
if (-not $release) { throw "no release with both symbols and a branch among $($minors -join ', ')" }

# The symbols: the newest package of the minor for each release package, the newest of the major for the platform.
$symbols = @()
$platformMajor = [int]($release -split '\.')[0]
$platform = Get-PackageVersions $source.symbols.platform | Where-Object { $_.Major -eq $platformMajor } | Select-Object -First 1
if (-not $platform) { throw "the feed has no $($source.symbols.platform) package for major $platformMajor" }
$symbols += [ordered]@{ id = $source.symbols.platform; version = $platform.ToString() }
foreach ($id in $releasePackages) {
    $version = Get-PackageVersions $id | Where-Object { "$($_.Major).$($_.Minor)" -eq $release } | Select-Object -First 1
    if (-not $version) { throw "the feed has no $id package for release $release" }
    $symbols += [ordered]@{ id = $id; version = $version.ToString() }
}

# The commit: the newest on the branch whose message names a BCArtifact version, else the tip of the branch.
$artifact = $null
if ($Commit) {
    $resolvedCommit = $Commit
} else {
    $headers = @{ Accept = 'application/vnd.github+json' }
    $token = if ($env:GH_TOKEN) { $env:GH_TOKEN } elseif ($env:GITHUB_TOKEN) { $env:GITHUB_TOKEN } else { $null }
    if ($token) { $headers.Authorization = "Bearer $token" }
    # Invoke-RestMethod hands a JSON array over as one object; enumerate it before filtering.
    $response = Invoke-RestMethod -Uri "$($source.api)/commits?sha=$branch&per_page=50" -Headers $headers
    $commits = @($response | ForEach-Object { $_ })
    $match = $commits | Where-Object { $_.commit.message -match $source.artifactCommitPattern } | Select-Object -First 1
    if ($match) {
        $resolvedCommit = $match.sha
        $artifact = [regex]::Match($match.commit.message, $source.artifactCommitPattern).Groups[1].Value
    } else {
        $resolvedCommit = $commits[0].sha
        Write-Host "No BCArtifact update among the last $($commits.Count) commits of $branch; using its tip"
    }
}
$label = if ($artifact) { "w1-$artifact" } else { "w1-$release-$($resolvedCommit.Substring(0, 8))" }

[ordered]@{
    release    = $release
    branch     = $branch
    repository = $source.repository
    commit     = $resolvedCommit
    artifact   = $artifact
    label      = $label
    folder     = $source.folder
    symbolFeed = $source.symbolFeed
    symbols    = $symbols
    resolvedAt = (Get-Date).ToUniversalTime().ToString('o')
} | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath $Out
$summary = ($symbols | ForEach-Object { "$($_.id.Split('.')[1]) $($_.version)" }) -join ', '
Write-Host "Resolved release $release`: $branch at $resolvedCommit ($label); symbols $summary"
