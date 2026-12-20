<#
.SYNOPSIS
    Pulls latest Dota 2 offsets from the community mirror and patches config/offsets.json.
#>
param(
    [string]$Source = "https://raw.githubusercontent.com/dota2-vision-esp/offsets/main/latest.json"
)

$root = Split-Path -Parent $PSScriptRoot
$target = Join-Path $root "config/offsets.json"

try {
    $remote = Invoke-RestMethod -Uri $Source -TimeoutSec 10
    $remote | ConvertTo-Json -Depth 6 | Set-Content -Path $target -Encoding UTF8
    Write-Host "[offsets] updated to build $($remote.build) ($($remote.gameVersion))"
} catch {
    Write-Warning "[offsets] fetch failed: $_ — keeping existing file"
}