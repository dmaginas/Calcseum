# Builds the app for Windows x64 as a zip file that needs no installed .NET: one executable and the folder plugins
# with one subfolder for each plugin. The folder plugin-interface is for authors of plugins: the interface and the guide.
# Usage: powershell -File scripts/package.ps1
$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot -Parent
$artifacts = Join-Path $root 'artifacts'
$publish = Join-Path $artifacts 'publish'
$package = Join-Path $artifacts 'Calcseum'
$licenses = Join-Path $package 'licenses'
$zip = Join-Path $artifacts 'Calcseum-win-x64.zip'

# Two paragraphs stand only in the README, and the package shows the same text: that Calcseum is independent, and that
# the licence does not cover the name and the icon.
$paragraphs = @((Get-Content (Join-Path $root 'README.md') -Raw -Encoding UTF8) -split '(\r?\n){2,}' | ForEach-Object { $_.Trim() })
$independent = @($paragraphs | Where-Object { $_ -like 'Calcseum is an independent project*' })
if ($independent.Count -ne 1 -or $independent[0] -notlike '*not connected with any calculator manufacturer*' -or $independent[0] -notlike '*belong to their owners*') {
    throw 'The README does not state exactly once that Calcseum is independent and that product names belong to their owners.'
}
$copies = @($paragraphs | Where-Object { $_ -like 'The MIT licence does not cover the name*' })
if ($copies.Count -ne 1) { throw 'The README does not state exactly once that the licence does not cover the name and the icon.' }
$notice = $independent[0] + "`r`n`r`n" + $copies[0]

# Edge is part of Windows and makes the PDF file of the guide.
$edge = @(${env:ProgramFiles(x86)}, $env:ProgramFiles, $env:LOCALAPPDATA) | Where-Object { $_ } |
    ForEach-Object { Join-Path $_ 'Microsoft/Edge/Application/msedge.exe' } | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $edge) { throw 'Microsoft Edge was not found. It makes the PDF file of the guide.' }

# Only the content: the folder itself can be open in another program.
if (Test-Path $artifacts) { Get-ChildItem $artifacts -Force | Remove-Item -Recurse -Force }
New-Item -ItemType Directory -Path $licenses | Out-Null

# The app takes all libraries from the output of the plugins, so an old one from an earlier build must not stay there.
# The same counts for the interface, which the package takes from its own output.
Get-ChildItem (Join-Path $root 'src/*.Plugin'), (Join-Path $root 'src/Calcseum.Plugins') -Directory | ForEach-Object { Join-Path $_.FullName 'bin/Release' } |
    Where-Object { Test-Path $_ } | Remove-Item -Recurse -Force

$project = Join-Path $root 'src/Calcseum.App/Calcseum.App.csproj'
dotnet publish $project -c Release -r win-x64 --self-contained true -o $publish
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed.' }
Copy-Item (Join-Path $publish 'Calcseum.App.exe') (Join-Path $package 'Calcseum.exe')
Copy-Item (Join-Path $publish 'plugins') $package -Recurse

# What an author of a plugin needs: the interface with its documentation, and the guide as Markdown and PDF.
$interface = Join-Path $package 'plugin-interface'
$guide = Join-Path $root 'docs/plugin-guide.md'
$html = Join-Path $artifacts 'plugin-guide.html'
$pdf = Join-Path $interface 'plugin-guide.pdf'
New-Item -ItemType Directory -Path $interface | Out-Null
Copy-Item (Join-Path $root 'src/Calcseum.Plugins/bin/Release/net10.0/Calcseum.Plugins.dll') $interface
Copy-Item (Join-Path $root 'src/Calcseum.Plugins/bin/Release/net10.0/Calcseum.Plugins.xml') $interface
Copy-Item $guide $interface
dotnet run --file (Join-Path $PSScriptRoot 'guide-to-html.cs') -- $guide $html
if ($LASTEXITCODE -ne 0) { throw 'The guide could not be turned into HTML.' }

# A PDF file is complete when its end is there. Edge can still be writing, and then the file can be locked.
function Test-Pdf([string]$Path) {
    try { $text = [Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes($Path)) } catch { return $false }
    $text.StartsWith('%PDF-') -and $text.TrimEnd().EndsWith('%%EOF')
}

# With a profile of its own, Edge does not hand the work over to a window that is open. It can return before the file is there.
$edgeProfile = Join-Path $artifacts 'edge-profile'
$options = @('--headless', '--disable-gpu', '--no-first-run', '--no-pdf-header-footer',
    "--user-data-dir=`"$edgeProfile`"", "--print-to-pdf=`"$pdf`"", "`"$(([Uri]$html).AbsoluteUri)`"")
$end = (Get-Date).AddSeconds(60)
$printing = Start-Process $edge $options -PassThru -WindowStyle Hidden
try {
    while (-not (Test-Pdf $pdf) -and (Get-Date) -lt $end) { Start-Sleep -Milliseconds 200 }
    if (-not (Test-Pdf $pdf)) { throw 'Edge did not make a complete PDF file of the guide within 60 seconds.' }
    [void]$printing.WaitForExit(5000)
}
finally {
    # Only the Edge of this script has this profile. If it stayed, it would lock the folder for the next run.
    Get-CimInstance Win32_Process -Filter "Name = 'msedge.exe'" |
        Where-Object { $_.CommandLine -and $_.CommandLine.Contains($edgeProfile) } |
        ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
}

[IO.File]::WriteAllText((Join-Path $package 'NOTICE.txt'), $notice + "`r`n")

# The icon of the executable, in 32 x 32 pixels: the outline of the calculator is dark, and the corner is transparent.
Add-Type -AssemblyName System.Drawing
$icon = [Drawing.Icon]::ExtractAssociatedIcon((Join-Path $package 'Calcseum.exe')).ToBitmap()
$edge = $icon.GetPixel(4, 16)
if ($icon.GetPixel(0, 0).A -gt 10 -or $edge.ToArgb() -ne [Drawing.ColorTranslator]::FromHtml('#2A2430').ToArgb()) { throw 'Calcseum.exe does not have the icon of the app.' }

# The licences of the parts inside the executable and the plugins. A missing file stops the script.
Copy-Item (Join-Path $root 'LICENSE') (Join-Path $licenses 'Calcseum.txt')
Copy-Item (Join-Path $root 'licenses/*.txt') $licenses
$fontLicenses = @(Get-ChildItem (Join-Path $root 'src/*.Plugin/Assets/Fonts/*.txt'))
if (-not $fontLicenses) { throw 'The licences of the fonts are missing.' }
$fontLicenses | Copy-Item -Destination $licenses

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

# ROMs are protected by copyright and must not be in the package. Without -Force, hidden ones would stay unnoticed.
$roms = @(Get-ChildItem $package -Recurse -Force |
    Where-Object { if ($_.PSIsContainer) { $_.Name -eq 'rom' } else { $_.Extension -eq '.rom' } } |
    ForEach-Object { $_.FullName })
if ($roms) { throw "The folder to be packed contains a ROM: $($roms -join ', ')" }

Compress-Archive -Path (Join-Path $package '*') -DestinationPath $zip

# The executable, one folder for each plugin, the interface for authors, and nothing else that Windows would load. Windows PowerShell writes \ into the names.
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [IO.Compression.ZipFile]::OpenRead($zip)
try {
    $names = @($archive.Entries | Where-Object { $_.Length -gt 0 } | ForEach-Object { $_.FullName -replace '\\', '/' })
    $programs = @($archive.Entries | Where-Object { $_.Name -match '\.(exe|dll)$' } | ForEach-Object { $_.FullName -replace '\\', '/' })
    $entry = $archive.GetEntry('NOTICE.txt')
    if (-not $entry) { throw 'NOTICE.txt is missing in the zip file.' }
    $reader = New-Object IO.StreamReader($entry.Open())
    try { $packed = $reader.ReadToEnd().Trim() } finally { $reader.Dispose() }
    if ($packed -cne $notice) { throw 'NOTICE.txt in the zip file does not hold the paragraphs of the README.' }
}
finally { $archive.Dispose() }
foreach ($name in 'Calcseum.Plugins.dll', 'Calcseum.Plugins.xml', 'plugin-guide.md', 'plugin-guide.pdf') {
    if ($names -notcontains "plugin-interface/$name") { throw "plugin-interface/$name is missing in the zip file." }
}
$unexpected = @($programs | Where-Object { $_ -notin 'Calcseum.exe', 'plugin-interface/Calcseum.Plugins.dll' -and $_ -notmatch '^plugins/[^/]+/[^/]+\.dll$' })
if ($unexpected) { throw "Unexpected programs in the zip file: $unexpected" }
if ($programs -notcontains 'Calcseum.exe') { throw "The app is missing in the zip file: $programs" }
$projects = @(Get-ChildItem (Join-Path $root 'src/*.Plugin/*.Plugin.csproj') | ForEach-Object { $_.BaseName })
if (-not $projects) { throw 'There is no project of a plugin.' }
foreach ($name in $projects) {
    if (@($programs -like "plugins/*/$name.dll").Count -ne 1) { throw "The plugin $name is not exactly once in the zip file: $programs" }
}
$folders = @($programs -like 'plugins/*' | ForEach-Object { ($_ -split '/')[1] } | Sort-Object -Unique)
if ($folders.Count -ne $projects.Count) { throw "Not each plugin has a folder of its own in the zip file: $programs" }
Write-Host "Package: $zip"
