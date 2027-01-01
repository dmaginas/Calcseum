# Builds the app for Windows x64, Linux x64, and macOS (Apple silicon and Intel), each as one file that needs no installed
# .NET: one executable and the folder plugins with one subfolder for each plugin. The folder plugin-interface is for
# authors of plugins: the interface and the guide. Windows gets a zip file, Linux and macOS a tar.gz file that keeps the
# right to run the program.
# Usage: powershell -File scripts/package.ps1
$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot -Parent
$artifacts = Join-Path $root 'artifacts'
$common = Join-Path $artifacts 'common'
$interface = Join-Path $common 'plugin-interface'
$commonLicenses = Join-Path $common 'licenses'

# The runtime of .NET, the name of the archive, and the suffix of the native libraries of SkiaSharp and HarfBuzzSharp.
$targets = @(
    @{ Runtime = 'win-x64'; Name = 'Calcseum-win-x64.zip'; Natives = 'Win32' },
    @{ Runtime = 'linux-x64'; Name = 'Calcseum-linux-x64.tar.gz'; Natives = 'Linux' },
    @{ Runtime = 'osx-arm64'; Name = 'Calcseum-macos-arm64.tar.gz'; Natives = 'macOS' },
    @{ Runtime = 'osx-x64'; Name = 'Calcseum-macos-x64.tar.gz'; Natives = 'macOS' }
)

# The version stands once, in Directory.Build.props. The app bundle of macOS names it too.
$version = ([xml](Get-Content (Join-Path $root 'Directory.Build.props') -Raw)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
if (-not $version) { throw 'Directory.Build.props names no version.' }
$plist = [xml](Get-Content (Join-Path $root 'src/Calcseum.App/Platforms/Info.plist') -Raw)
$keys = @($plist.plist.dict.ChildNodes)
foreach ($key in 'CFBundleShortVersionString', 'CFBundleVersion') {
    $index = [array]::FindIndex($keys, [Predicate[object]] { param($node) $node.Name -eq 'key' -and $node.InnerText -eq $key })
    if ($index -lt 0 -or $keys[$index + 1].InnerText -ne $version) { throw "Info.plist does not name the version $version in $key." }
}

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
New-Item -ItemType Directory -Path $interface, $commonLicenses | Out-Null

$project = Join-Path $root 'src/Calcseum.App/Calcseum.App.csproj'
$pluginProjects = @(Get-ChildItem (Join-Path $root 'src/*.Plugin/*.Plugin.csproj') | ForEach-Object { $_.BaseName })
if (-not $pluginProjects) { throw 'There is no project of a plugin.' }

function Publish-App([string]$Runtime) {
    # The app takes all libraries from the output of the plugins, so an old one from an earlier build must not stay there.
    # The same counts for the interface, which the package takes from its own output.
    Get-ChildItem (Join-Path $root 'src/*.Plugin'), (Join-Path $root 'src/Calcseum.Plugins') -Directory | ForEach-Object { Join-Path $_.FullName 'bin/Release' } |
        Where-Object { Test-Path $_ } | Remove-Item -Recurse -Force
    $output = Join-Path $artifacts "publish/$Runtime"
    # Its output goes to the screen, or it would be returned with the folder.
    dotnet publish $project -c Release -r $Runtime --self-contained true -o $output | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish for $Runtime failed." }
    $output
}

# A PDF file is complete when its end is there. Edge can still be writing, and then the file can be locked.
function Test-Pdf([string]$Path) {
    try { $text = [Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes($Path)) } catch { return $false }
    $text.StartsWith('%PDF-') -and $text.TrimEnd().EndsWith('%%EOF')
}

function New-PluginInterface {
    # What an author of a plugin needs: the interface with its documentation, and the guide as Markdown and PDF.
    $guide = Join-Path $root 'docs/plugin-guide.md'
    $html = Join-Path $artifacts 'plugin-guide.html'
    $pdf = Join-Path $interface 'plugin-guide.pdf'
    Copy-Item (Join-Path $root 'src/Calcseum.Plugins/bin/Release/net10.0/Calcseum.Plugins.dll') $interface
    Copy-Item (Join-Path $root 'src/Calcseum.Plugins/bin/Release/net10.0/Calcseum.Plugins.xml') $interface
    Copy-Item $guide $interface
    dotnet run --file (Join-Path $PSScriptRoot 'guide-to-html.cs') -- $guide $html
    if ($LASTEXITCODE -ne 0) { throw 'The guide could not be turned into HTML.' }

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
}

# The licences that all packages share: Calcseum, the libraries without a file of their own, and the fonts.
Copy-Item (Join-Path $root 'LICENSE') (Join-Path $commonLicenses 'Calcseum.txt')
Copy-Item (Join-Path $root 'licenses/*.txt') $commonLicenses
$fontLicenses = @(Get-ChildItem (Join-Path $root 'src/*.Plugin/Assets/Fonts/*.txt'))
if (-not $fontLicenses) { throw 'The licences of the fonts are missing.' }
$fontLicenses | Copy-Item -Destination $commonLicenses -Force

# These parts carry the licence in their NuGet package; the restore of the last publish says which version was used.
function Copy-RuntimeLicenses([hashtable]$Target, [string]$Licenses) {
    $assets = Get-Content (Join-Path $root 'src/Calcseum.App/obj/project.assets.json') -Raw | ConvertFrom-Json
    $nuget = $assets.project.restore.packagesPath
    $versions = @{}
    foreach ($library in $assets.libraries.PSObject.Properties.Name) {
        $id, $libraryVersion = $library -split '/'
        $versions[$id] = $libraryVersion
    }
    function Copy-PackageLicense([string]$Id, [string]$Version, [string]$File, [string]$Name) {
        if (-not $Version) { throw "The restore does not name the version of $Id." }
        Copy-Item (Join-Path $nuget "$($Id.ToLowerInvariant())/$Version/$File") (Join-Path $Licenses $Name)
    }
    $skia = "SkiaSharp.NativeAssets.$($Target.Natives)"
    Copy-PackageLicense $skia $versions[$skia] 'LICENSE.txt' 'SkiaSharp.txt'
    Copy-PackageLicense $skia $versions[$skia] 'THIRD-PARTY-NOTICES.txt' 'SkiaSharp-NOTICES.txt'
    $harfBuzz = "HarfBuzzSharp.NativeAssets.$($Target.Natives)"
    Copy-PackageLicense $harfBuzz $versions[$harfBuzz] 'LICENSE.txt' 'HarfBuzzSharp.txt'
    Copy-PackageLicense $harfBuzz $versions[$harfBuzz] 'THIRD-PARTY-NOTICES.txt' 'HarfBuzzSharp-NOTICES.txt'
    if ($Target.Runtime -like 'win-*') {
        $angle = 'Avalonia.Angle.Windows.Natives'
        Copy-PackageLicense $angle $versions[$angle] 'LICENSE' 'ANGLE.txt'
    }
    $runtime = "Microsoft.NETCore.App.Runtime.$($Target.Runtime)"
    $download = $assets.project.frameworks.'net10.0'.downloadDependencies | Where-Object { $_.name -eq $runtime }
    if (-not $download) { throw "The restore does not name the version of $runtime." }
    $runtimeVersion = ($download.version -split '[\[,\s]+' | Where-Object { $_ })[0]
    Copy-PackageLicense $runtime $runtimeVersion 'LICENSE.TXT' 'DotNet.txt'
    Copy-PackageLicense $runtime $runtimeVersion 'THIRD-PARTY-NOTICES.TXT' 'DotNet-NOTICES.txt'
}

# The executable of the package, one folder for each plugin, the interface for authors, and no other program.
# $Programs are the paths with / of all files *.exe, *.dll, *.so, and *.dylib; $Folder is the folder of plugins.
function Test-Programs([string[]]$Programs, [string]$App, [string]$Plugins) {
    $unexpected = @($Programs | Where-Object { $_ -ne 'plugin-interface/Calcseum.Plugins.dll' -and $_ -notmatch "^$([regex]::Escape($Plugins))/[^/]+/[^/]+\.dll$" })
    if ($unexpected) { throw "Unexpected programs in the package: $unexpected" }
    foreach ($name in $pluginProjects) {
        if (@($Programs -like "$Plugins/*/$name.dll").Count -ne 1) { throw "The plugin $name is not exactly once in the package: $Programs" }
    }
    $folders = @($Programs -like "$Plugins/*" | ForEach-Object { ($_.Substring($Plugins.Length + 1) -split '/')[0] } | Sort-Object -Unique)
    if ($folders.Count -ne $pluginProjects.Count) { throw "Not each plugin has a folder of its own in the package: $Programs" }
}

$sums = @()
foreach ($target in $targets) {
    $publish = Publish-App $target.Runtime
    if (-not (Get-ChildItem $interface -File)) { New-PluginInterface }

    $package = Join-Path $artifacts "package/$($target.Runtime)"
    $licenses = Join-Path $package 'licenses'
    New-Item -ItemType Directory -Path $package | Out-Null
    Copy-Item $interface $package -Recurse
    Copy-Item $commonLicenses $package -Recurse
    Copy-RuntimeLicenses $target $licenses
    [IO.File]::WriteAllText((Join-Path $package 'NOTICE.txt'), $notice + "`r`n")

    if ($target.Runtime -like 'win-*') {
        $app = 'Calcseum.exe'
        $plugins = 'plugins'
        Copy-Item (Join-Path $publish 'Calcseum.App.exe') (Join-Path $package $app)
        Copy-Item (Join-Path $publish 'plugins') $package -Recurse

        # The icon of the executable, in 32 x 32 pixels: the outline of the calculator is dark, and the corner is transparent.
        Add-Type -AssemblyName System.Drawing
        $icon = [Drawing.Icon]::ExtractAssociatedIcon((Join-Path $package $app)).ToBitmap()
        $outline = $icon.GetPixel(4, 16)
        if ($icon.GetPixel(0, 0).A -gt 10 -or $outline.ToArgb() -ne [Drawing.ColorTranslator]::FromHtml('#2A2430').ToArgb()) { throw "$app does not have the icon of the app." }
    }
    elseif ($target.Runtime -like 'linux-*') {
        # An executable of Linux cannot contain an icon; add-to-menu.sh adds an entry with calcseum.png to the menu.
        $app = 'Calcseum.App'
        $plugins = 'plugins'
        foreach ($file in $app, 'calcseum.png', 'add-to-menu.sh') { Copy-Item (Join-Path $publish $file) $package }
        Copy-Item (Join-Path $publish 'plugins') $package -Recurse
        $runnable = @($app, 'add-to-menu.sh')
    }
    else {
        # On macOS, the app bundle has the icon and contains the plugins. The debug files stay out, as on Windows.
        $app = 'Calcseum.app/Contents/MacOS/Calcseum.App'
        $plugins = 'Calcseum.app/Contents/MacOS/plugins'
        Copy-Item (Join-Path $publish 'bundle/Calcseum.app') $package -Recurse
        Get-ChildItem (Join-Path $package 'Calcseum.app/Contents/MacOS') -File | Where-Object { $_.Name -ne 'Calcseum.App' } | Remove-Item
        foreach ($file in 'Calcseum.app/Contents/Info.plist', 'Calcseum.app/Contents/Resources/calcseum.icns') {
            if (-not (Test-Path (Join-Path $package $file))) { throw "$file is missing in the package for $($target.Runtime)." }
        }
        $runnable = @($app)
    }

    # ROMs are protected by copyright and must not be in the package. Without -Force, hidden ones would stay unnoticed.
    $roms = @(Get-ChildItem $package -Recurse -Force |
        Where-Object { if ($_.PSIsContainer) { $_.Name -eq 'rom' } else { $_.Extension -eq '.rom' } } |
        ForEach-Object { $_.FullName })
    if ($roms) { throw "The folder to be packed contains a ROM: $($roms -join ', ')" }

    $files = @(Get-ChildItem $package -Recurse -File -Force | ForEach-Object { $_.FullName.Substring($package.Length + 1) -replace '\\', '/' })
    foreach ($name in 'Calcseum.Plugins.dll', 'Calcseum.Plugins.xml', 'plugin-guide.md', 'plugin-guide.pdf') {
        if ($files -notcontains "plugin-interface/$name") { throw "plugin-interface/$name is missing in the package for $($target.Runtime)." }
    }
    if ($files -notcontains $app) { throw "The app is missing in the package for $($target.Runtime)." }
    Test-Programs @($files | Where-Object { $_ -match '\.(exe|dll|so|dylib)$' -and $_ -ne $app }) $app $plugins

    $archive = Join-Path $artifacts $target.Name
    if ($target.Runtime -like 'win-*') {
        Compress-Archive -Path (Join-Path $package '*') -DestinationPath $archive

        # Windows PowerShell writes \ into the names.
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        $zip = [IO.Compression.ZipFile]::OpenRead($archive)
        try {
            $names = @($zip.Entries | Where-Object { $_.Length -gt 0 } | ForEach-Object { $_.FullName -replace '\\', '/' })
            if (Compare-Object ($names | Sort-Object) ($files | Sort-Object)) { throw 'The zip file does not hold the same files as the package.' }
            $reader = New-Object IO.StreamReader($zip.GetEntry('NOTICE.txt').Open())
            try { $packed = $reader.ReadToEnd().Trim() } finally { $reader.Dispose() }
            if ($packed -cne $notice) { throw 'NOTICE.txt in the zip file does not hold the paragraphs of the README.' }
        }
        finally { $zip.Dispose() }
    }
    else {
        dotnet run --file (Join-Path $PSScriptRoot 'pack-tar.cs') -- $package $archive 'Calcseum' @runnable
        if ($LASTEXITCODE -ne 0) { throw "The tar.gz file for $($target.Runtime) could not be made." }
    }
    $sums += "$((Get-FileHash $archive -Algorithm SHA256).Hash.ToLowerInvariant())  $($target.Name)"
}

[IO.File]::WriteAllText((Join-Path $artifacts 'SHA256SUMS.txt'), ($sums -join "`n") + "`n")
Write-Host "Version $version"
$sums | ForEach-Object { Write-Host $_ }
