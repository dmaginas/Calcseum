# Build Calcseum

How to get from the source code to a running app, and to a package that you can pass on. If you only want to write a calculator of your own, you need no source code; follow the [plugin guide](docs/plugin-guide.md).

## What you need

| For | You need |
|---|---|
| Build, test, run | The [.NET 10 SDK](https://dotnet.microsoft.com/download), and access to [nuget.org](https://www.nuget.org) for the first build |
| Package for Windows | Also Windows with Microsoft Edge, which makes the PDF file of the plugin guide |
| Draw the icon again | Also [uv](https://docs.astral.sh/uv/); only needed after a change of the drawing |

`dotnet --list-sdks` shows the installed SDKs; one line has to start with `10.`. Development and tests happen on Windows.

## Build and run

Run all commands of this file in the root folder of the repository.

```sh
git clone https://github.com/dmaginas/Calcseum.git
cd Calcseum
dotnet build Calcseum.slnx
dotnet run --project src/Calcseum.App
```

The app is then in `src/Calcseum.App/bin/Debug/net10.0`. To start with a certain model, put its name behind `--`:

```sh
dotnet run --project src/Calcseum.App -- --model "Casio MG-880"
```

Warnings count as errors, so a build with a warning fails.

## Test

```sh
dotnet test Calcseum.slnx
```

This takes a few minutes, because the tests of the plugins and of the app open windows without showing them. While you work on one model, its own projects are enough:

| Part | Engine, fast | Window and keys, slower |
|---|---|---|
| HP-35 | `dotnet test tests/Calcseum.Hp35.Tests` | `dotnet test tests/Calcseum.Hp35.Plugin.Tests` |
| TI-Datamath | `dotnet test tests/Calcseum.Datamath.Tests` | `dotnet test tests/Calcseum.Datamath.Plugin.Tests` |
| Casio MG-880 | `dotnet test tests/Calcseum.CasioMg880.Tests` | `dotnet test tests/Calcseum.CasioMg880.Plugin.Tests` |
| Sharp EL-531TH | `dotnet test tests/Calcseum.SharpEl531th.Tests` | `dotnet test tests/Calcseum.SharpEl531th.Plugin.Tests` |
| App and plugin guide | | `dotnet test tests/Calcseum.App.Tests` |

Some tests of the HP-35 need the original program. They read it from `roms/hp-35-v2.rom` in the repository, in the form that the section [ROM file](README.md#rom-file) of the README describes. Without the file they are skipped, and that is no error. Git ignores the folder `roms`; never commit a ROM.

## Package for Windows

```sh
powershell -ExecutionPolicy Bypass -File scripts/package.ps1
```

This creates `artifacts/Calcseum-win-x64.zip`, which runs on Windows x64 without an installed .NET. The README says [what is inside](README.md#package-for-windows).

- The script deletes the content of `artifacts` first. Keep no files of your own there.
- It runs no tests. Run them before.
- It checks the result and stops with a message if something is wrong, for example if a plugin or a licence is missing, or if a file `*.rom` or a folder `rom` is among the files to be packed. Do not pass on a zip file if the script ended with an error.
- The package takes two paragraphs from the end of `README.md` for `NOTICE.txt`. If you change how they begin, the script stops.

## Linux and macOS

There are no finished packages for these systems yet, but you can build the app for them, also on Windows. Choose an empty folder outside of the repository for `<folder>`.

**Linux**

```sh
dotnet publish src/Calcseum.App -c Release -r linux-x64 --self-contained true -o <folder>
```

If you published on Windows, run `chmod +x Calcseum.App` in that folder on Linux. Then `sh add-to-menu.sh` adds Calcseum with its icon to the application menu. Run it again after you moved the folder.

Tried on 2026-12-24 with Ubuntu 26.04 LTS in a virtual machine, published on Windows: all four models run, a calculator can be moved and changed in size, the MG-880 plays its sound, and the entry in the application menu works.

**macOS**

```sh
dotnet publish src/Calcseum.App -c Release -r osx-arm64 --self-contained true -o <folder>
```

For a Mac with an Intel processor, use `osx-x64`. The command creates `bundle/Calcseum.app` with the icon. It is not signed and not tested, because no Mac was available. If you published on Windows, run `chmod +x bundle/Calcseum.app/Contents/MacOS/Calcseum.App` first.

## Icon

`scripts/draw-icon.py` draws the icon in all sizes and writes the files into `src/Calcseum.App/Assets`:

```sh
uv run --no-project --with pillow scripts/draw-icon.py
```

## How the plugins get into the app

The app has no reference to the types of a model. The build puts each project `src/*.Plugin` into its own subfolder of `plugins` beside the app, for example `plugins/hp-35`. A new model needs no change to the app: its project names the subfolder in the property `PluginFolder`, the name of the model in lower case. Add the project and its tests to `Calcseum.slnx`, so that the commands above include them.

## If something fails

| What you see | What helps |
|---|---|
| `NETSDK1045`: the SDK does not support .NET 10.0 | Install the .NET 10 SDK |
| The build cannot copy a file because another process uses it | Close a running Calcseum and build again |
| `MSB4018` in `AvaloniaBuildTasks` | Another process used a file at that moment. Build again |
| The project "sets no property PluginFolder" | Add `PluginFolder` to the project of the plugin |
| `Microsoft Edge was not found` | Only the package needs it. Install Edge |
