# Builds the app for Windows x64 as a zip file with one executable that needs no installed .NET.
# Usage: powershell -File scripts/package.ps1
$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot -Parent
$artifacts = Join-Path $root 'artifacts'
$publish = Join-Path $artifacts 'publish'
$package = Join-Path $artifacts 'Calcseum'
$licenses = Join-Path $package 'licenses'
$zip = Join-Path $artifacts 'Calcseum-win-x64.zip'

# Only the content: the folder itself can be open in another program.
if (Test-Path $artifacts) { Get-ChildItem $artifacts -Force | Remove-Item -Recurse -Force }
New-Item -ItemType Directory -Path $licenses | Out-Null

$project = Join-Path $root 'src/Calcseum.App/Calcseum.App.csproj'
dotnet publish $project -c Release -r win-x64 --self-contained true -o $publish
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed.' }
Copy-Item (Join-Path $publish 'Calcseum.App.exe') (Join-Path $package 'Calcseum.exe')

# The licences of the parts inside the executable. A missing file stops the script.
Copy-Item (Join-Path $root 'LICENSE') (Join-Path $licenses 'Calcseum.txt')
Copy-Item (Join-Path $root 'licenses/*.txt') $licenses
Copy-Item (Join-Path $root 'src/Calcseum.App/Assets/Fonts/*.txt') $licenses

# These parts carry the licence in their NuGet package; the restore says which version was used.
$assets = Get-Content (Join-Path $root 'src/Calcseum.App/obj/project.assets.json') -Raw | ConvertFrom-Json
$nuget = $assets.project.restore.packagesPath
function Copy-PackageLicense([string]$Id, [string]$Version, [string]$File, [string]$Target) {
    Copy-Item (Join-Path $nuget "$($Id.ToLowerInvariant())/$Version/$File") (Join-Path $licenses $Target)
}

$versions = @{}
foreach ($library in $assets.libraries.PSObject.Properties.Name) {
    $id, $version = $library -split '/'
    $versions[$id] = $version
}

$skia = 'SkiaSharp.NativeAssets.Win32'
Copy-PackageLicense $skia $versions[$skia] 'LICENSE.txt' 'SkiaSharp.txt'
Copy-PackageLicense $skia $versions[$skia] 'THIRD-PARTY-NOTICES.txt' 'SkiaSharp-NOTICES.txt'
$harfBuzz = 'HarfBuzzSharp.NativeAssets.Win32'
Copy-PackageLicense $harfBuzz $versions[$harfBuzz] 'LICENSE.txt' 'HarfBuzzSharp.txt'
Copy-PackageLicense $harfBuzz $versions[$harfBuzz] 'THIRD-PARTY-NOTICES.txt' 'HarfBuzzSharp-NOTICES.txt'
$angle = 'Avalonia.Angle.Windows.Natives'
Copy-PackageLicense $angle $versions[$angle] 'LICENSE' 'ANGLE.txt'

$runtime = 'Microsoft.NETCore.App.Runtime.win-x64'
$download = $assets.project.frameworks.'net10.0'.downloadDependencies | Where-Object { $_.name -eq $runtime }
if (-not $download) { throw "The restore does not name the version of $runtime." }
$runtimeVersion = ($download.version -split '[\[,\s]+' | Where-Object { $_ })[0]
Copy-PackageLicense $runtime $runtimeVersion 'LICENSE.TXT' 'DotNet.txt'
Copy-PackageLicense $runtime $runtimeVersion 'THIRD-PARTY-NOTICES.TXT' 'DotNet-NOTICES.txt'

Compress-Archive -Path (Join-Path $package '*') -DestinationPath $zip

# The executable and nothing else that Windows would load beside it.
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [IO.Compression.ZipFile]::OpenRead($zip)
try { $programs = @($archive.Entries | Where-Object { $_.Name -match '\.(exe|dll)$' } | ForEach-Object { $_.FullName }) }
finally { $archive.Dispose() }
if (($programs -join ' ') -ne 'Calcseum.exe') { throw "Unexpected programs in the zip file: $programs" }
Write-Host "Package: $zip"
