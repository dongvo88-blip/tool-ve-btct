param(
    [switch]$Install
)

$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $PSScriptRoot
$CadProj = Join-Path $Root "src\ToolVeBTCT.Cad\ToolVeBTCT.Cad.csproj"
$BundleSrc = Join-Path $Root "bundle\ToolVeBTCT.bundle"
$DistBundle = Join-Path $Root "dist\ToolVeBTCT.bundle"

Write-Host "[ToolVeBTCT] Building Release (net47, net48, net8.0-windows)..." -ForegroundColor Cyan
dotnet build $CadProj -c Release
if ($LASTEXITCODE -ne 0) { throw "Build failed." }

if (Test-Path $DistBundle) {
    Remove-Item $DistBundle -Recurse -Force
}
New-Item -ItemType Directory -Path $DistBundle -Force | Out-Null
Copy-Item (Join-Path $BundleSrc "PackageContents.xml") (Join-Path $DistBundle "PackageContents.xml") -Force

$Targets = @(
    @{ Tfm = "net47"; Dll = "ToolVeBTCT.ACAD2020.dll" },
    @{ Tfm = "net48"; Dll = "ToolVeBTCT.ACAD2021_2024.dll" },
    @{ Tfm = "net8.0-windows"; Dll = "ToolVeBTCT.ACAD2025_2026.dll" }
)

foreach ($t in $Targets) {
    $srcDir = Join-Path $Root "src\ToolVeBTCT.Cad\bin\Release\$($t.Tfm)"
    $dstDir = Join-Path $DistBundle "Contents\$($t.Tfm)"
    New-Item -ItemType Directory -Path $dstDir -Force | Out-Null

    Copy-Item (Join-Path $srcDir $t.Dll) $dstDir -Force
    Copy-Item (Join-Path $srcDir "ToolVeBTCT.Core.dll") $dstDir -Force
}

Write-Host "[ToolVeBTCT] Bundle packaged at: $DistBundle" -ForegroundColor Green

if ($Install) {
    $PluginDir = Join-Path $env:APPDATA "Autodesk\ApplicationPlugins\ToolVeBTCT.bundle"
    if (Test-Path $PluginDir) {
        Remove-Item $PluginDir -Recurse -Force
    }
    New-Item -ItemType Directory -Path (Split-Path -Parent $PluginDir) -Force | Out-Null
    Copy-Item $DistBundle $PluginDir -Recurse -Force
    Write-Host "[ToolVeBTCT] Installed to: $PluginDir" -ForegroundColor Green
    Write-Host "Hay khoi dong lai AutoCAD va go lenh BT_DAM hoac BT_D." -ForegroundColor Yellow
}
