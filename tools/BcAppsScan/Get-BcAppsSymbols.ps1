#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Downloads the resolved release's symbol packages from Microsoft's public symbol feed and extracts their .app files.

.DESCRIPTION
    Reads the release that Resolve-BcAppsRelease.ps1 wrote: the NuGet v3 service index of the feed and one package id
    and version per symbol. Resolves the feed's package base address, downloads each <id>.<version>.nupkg and extracts the .app files
    into -Destination, the folder to pass to `BcAppsScan run --symbols`. A package whose marker file exists in the
    destination is skipped.

.PARAMETER Resolved
    The JSON file written by Resolve-BcAppsRelease.ps1.

.PARAMETER Destination
    Folder that receives the .app files.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string]$Resolved,
    [Parameter(Mandatory)] [string]$Destination
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem

$pin = Get-Content -Raw -LiteralPath $Resolved | ConvertFrom-Json
# ZipFile resolves a relative path against the process directory, not against the PowerShell location.
$Destination = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destination)
New-Item -ItemType Directory -Force -Path $Destination | Out-Null
$index = Invoke-RestMethod -Uri $pin.symbolFeed
$baseAddress = ($index.resources | Where-Object { $_.'@type' -like 'PackageBaseAddress/*' } | Select-Object -First 1).'@id'
if (-not $baseAddress) { throw "the feed $($pin.symbolFeed) has no PackageBaseAddress resource" }

foreach ($symbol in $pin.symbols) {
    $id = $symbol.id.ToLowerInvariant()
    $version = $symbol.version.ToLowerInvariant()
    $marker = Join-Path $Destination "$id.$version.txt"
    if (Test-Path -LiteralPath $marker) {
        Write-Host "Symbols $($symbol.id) $($symbol.version) are present"
        continue
    }

    $nupkg = Join-Path $Destination "$id.$version.nupkg"
    Invoke-WebRequest -Uri "$baseAddress$id/$version/$id.$version.nupkg" -OutFile $nupkg
    $archive = [IO.Compression.ZipFile]::OpenRead($nupkg)
    try {
        $apps = @($archive.Entries | Where-Object { $_.Name -like '*.app' })
        foreach ($entry in $apps) {
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, (Join-Path $Destination $entry.Name), $true)
        }
    } finally {
        $archive.Dispose()
    }
    Remove-Item -LiteralPath $nupkg
    ($apps | ForEach-Object Name) -join "`n" | Set-Content -LiteralPath $marker
    Write-Host "Symbols $($symbol.id) $($symbol.version): $($apps.Count) .app file(s) extracted"
}
