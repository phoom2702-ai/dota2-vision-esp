param(
    [string]$Configuration = "Release",
    [switch]$Publish
)

$root = Split-Path -Parent $PSScriptRoot
Push-Location $root

dotnet build src/Dota2Vision.Host/Dota2Vision.Host.csproj -c $Configuration
dotnet build plugins/aim-assist/Dota2Vision.Plugin.AimAssist.csproj -c $Configuration
dotnet build plugins/radar-overlay/Dota2Vision.Plugin.RadarOverlay.csproj -c $Configuration

if ($Publish) {
    $out = Join-Path $root "artifacts/publish"
    dotnet publish src/Dota2Vision.Host/Dota2Vision.Host.csproj -c $Configuration -o $out
    $pluginOut = Join-Path $root "plugins/dist"
    New-Item -ItemType Directory -Force -Path $pluginOut | Out-Null
    Copy-Item "plugins/aim-assist/bin/$Configuration/net9.0-windows/Dota2Vision.Plugin.AimAssist.dll" $pluginOut
    Copy-Item "plugins/radar-overlay/bin/$Configuration/net9.0-windows/Dota2Vision.Plugin.RadarOverlay.dll" $pluginOut
}

Pop-Location