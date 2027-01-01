# Build Calcseum

How to get from the source code to a running app, and to a package that you can pass on. If you only want to write a calculator of your own, you need no source code; follow the [plugin guide](docs/plugin-guide.md).

## What you need

| For | You need |
|---|---|
| Build, test, run | The [.NET 10 SDK](https://dotnet.microsoft.com/download), and access to [nuget.org](https://www.nuget.org) for the first build |
| Packages | Also Windows with Microsoft Edge, which makes the PDF file of the plugin guide |
| Web version | [Node.js](https://nodejs.org) 24 or newer, and access to [npmjs.com](https://www.npmjs.com) for the first build. The desktop app does not need it |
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
| HP 48GX | `dotnet test tests/Calcseum.Hp48gx.Tests` | `dotnet test tests/Calcseum.Hp48gx.Plugin.Tests` |
| TI-30X Plus MathPrint | `dotnet test tests/Calcseum.Ti30xPlus.Tests` | `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` |
| Saturn processor | `dotnet test tests/Calcseum.Saturn.Tests` | |
| App and plugin guide | | `dotnet test tests/Calcseum.App.Tests` |

Some tests read their keys and expected displays from files in `tests/cases`. The [web version](#web-version) reads `datamath.json` too, so run the tests of both after a change. The web HP-35, the web MG-880, the web EL-531TH, the web CFX-400, and the web TI-30X Plus are in the repository [calcseum-models](https://github.com/dmaginas/calcseum-models) and have copies of their files: `hp-35*.json` in `models/hp-35/cases`, `mg-880.json` in `models/mg-880/cases`, `el-531th*.json` in `models/el-531th/cases`, `cfx-400.json` in `models/cfx-400/cases`, and `ti-30x-plus.json` in `models/ti-30x-plus/cases`. The originals are here: after a change, copy them there. The tests of that repository fail while the files differ.

| File | Content |
|---|---|
| `datamath.json` | TI-Datamath: keys with the expected displays in brackets |
| `hp-35.json` | HP-35: keys, and the displays after the last of them. `*` means that the display blinks, and `\|` stands before the exponent |
| `hp-35-functions.json` | HP-35: arguments and results of the functions, calculated with mpmath |
| `hp-35-rom.json` | HP-35 with the original program, version 2: keys and displays in the form of `hp-35.json` |
| `mg-880.json` | Casio MG-880: keys with the expected displays in brackets, with the lit signs `K` and `M` after a colon |
| `el-531th.json` | Sharp EL-531TH: keys with the expected displays in brackets, both lines as `[equation\|number]`, and the lit signs in braces |
| `el-531th-bases.json` | Sharp EL-531TH: the cases in the form of `el-531th.json` that press ▶BIN, ▶PEN, ▶OCT, ▶HEX, or ▶DEC |
| `el-531th-statistics.json` | Sharp EL-531TH: the cases in the form of `el-531th.json` that choose STAT in the menu MODE |
| `ti-30x-plus.json` | TI-30X Plus MathPrint: keys with checks, `[entry\|result]` for the newest pair of the history, `[entry]` for the entry line, `<line; line>` for all visible lines, and the signs in braces; the web model reads its copy |
| `hp-48gx.json` | HP 48GX with the original program: keys and the text of the display after them |
| `saturn.json` | Saturn processor: the code of an instruction, the state before it, and everything that it changes, with its time |

Some tests of the HP-35 need the original program. They read it from `roms/hp-35-v2.rom` in the repository, in the form that the section [ROM file](README.md#rom-file) of the README describes. You need the right to use this file. The tests of calcseum-models read the same file, if this repository is in the folder beside it. Some tests of the HP 48GX read its original program, revision K, from `roms/gxrom-k`, in the form that the section [HP 48GX](README.md#hp-48gx) describes. Without these files the tests are skipped, and that is no error. Git ignores the folder `roms`; never commit a ROM.

## Packages

```sh
powershell -ExecutionPolicy Bypass -File scripts/package.ps1
```

This creates four packages in `artifacts`, each of which runs without an installed .NET, and `SHA256SUMS.txt` with their checksums:

| File | For |
|---|---|
| `Calcseum-win-x64.zip` | Windows x64 |
| `Calcseum-linux-x64.tar.gz` | Linux x64 |
| `Calcseum-macos-arm64.tar.gz` | macOS with Apple silicon |
| `Calcseum-macos-x64.tar.gz` | macOS with an Intel processor |

The README says [what is inside](README.md#packages). The script runs on Windows, because Edge makes the PDF file of the plugin guide.

- The script deletes the content of `artifacts` first. Keep no files of your own there.
- It runs no tests. Run them before.
- It checks the result and stops with a message if something is wrong, for example if a plugin or a licence is missing, or if a file `*.rom` or a folder `rom` is among the files to be packed. Do not pass on a package if the script ended with an error.
- The package takes two paragraphs from the end of `README.md` for `NOTICE.txt`. If you change how they begin, the script stops.
- The version stands in `Directory.Build.props`, and the same number in `src/Calcseum.App/Platforms/Info.plist` for macOS. The script stops if they differ. The tag of a release has this number, for example `v1.1.0`.
- A zip file made on Windows loses the right to run a program. So `scripts/pack-tar.cs` packs the files for Linux and macOS as tar.gz and sets this right for the executable and for `add-to-menu.sh`.
- The SDK signs the executable for macOS ad hoc, also on Windows, so it runs on Apple silicon. It is not signed by a developer.

Tried on 2026-12-24 with Ubuntu 26.04 LTS in a virtual machine, published on Windows: all four models of that time run, a calculator can be moved and changed in size, the MG-880 plays its sound, and the entry in the application menu works. The packages for macOS are not tested, because no Mac was available.

## Linux and macOS without the script

You can also publish the app for a single system, also on Windows. Choose an empty folder outside of the repository for `<folder>`.

```sh
dotnet publish src/Calcseum.App -c Release -r linux-x64 --self-contained true -o <folder>
dotnet publish src/Calcseum.App -c Release -r osx-arm64 --self-contained true -o <folder>
```

For a Mac with an Intel processor, use `osx-x64`. On macOS, the command creates `bundle/Calcseum.app` with the icon. If you published on Windows, run `chmod +x Calcseum.App` on Linux, or `chmod +x bundle/Calcseum.app/Contents/MacOS/Calcseum.App` on macOS, first. On Linux, `sh add-to-menu.sh` then adds Calcseum with its icon to the application menu.

## Web version

The web version is in the folder `web`. These commands lead from a fresh clone to a tested site:

```sh
git clone https://github.com/dmaginas/Calcseum.git
cd Calcseum/web
npm ci
npx playwright install chromium firefox webkit
npm test
```

`npx playwright install` loads the browsers for the tests, a few hundred megabytes. On Linux, add `--with-deps`. `npm test` checks the types, tests the engines, builds the site into `web/dist`, and tests the built site in the three browsers; WebKit is close to Safari. It takes a few minutes. All further commands of this section run in the folder `web`:

| Command | What it does |
|---|---|
| `npm run dev` | Shows the site while you work on it; a change appears at once. The licences and the icon are missing there, and the external models too, see below |
| `npm run check` | Checks the types |
| `npm run test:unit` | Tests the engines, fast |
| `npm run build` | Builds the site into `web/dist` |
| `npm run test:browser` | Tests the built site; build it first |

**Try it on a phone**

```sh
npm run build
npm run preview -- --host
```

The command shows an address behind `Network`, for example `http://192.168.0.10:4173/`. Open it on a phone in the same network. If there are several, take the one of the network that the phone uses, for example `WLAN`. If Windows asks, allow the access for private networks. Ctrl+C ends the server.

**The models of calcseum-models on your own computer**

The HP-35, the MG-880, the HP 48GX, the EL-531TH, the CFX-400, and the TI-30X Plus come from `calcseum-models.emaginasion.com`, and this server allows only the real site to show them. So `npm run dev` and `npm run preview` show a message in their place after 10 seconds; the Datamath works. To see them too, clone [calcseum-models](https://github.com/dmaginas/calcseum-models) into the folder beside this repository, and run `npm ci` and `npm run dev` there. Then replace `https://calcseum-models.emaginasion.com` in `web/public/models.json` with `http://localhost:5180`, in `ownServers` too, and run `npm run dev` here. Do not commit this change. It works only on the same computer, not on a phone.

**Upload**

There are two sites. Upload `dist` of [calcseum-models](https://github.com/dmaginas/calcseum-models#upload) **first**, and then this site with its `models.json`. Otherwise the list names a model that is not there yet, and a visitor sees a message in its place.

Copy the content of `web/dist` into a folder of the web server, for example `/products/calcseum/`. Nothing has to be configured, and the name of the folder does not matter, because all paths are relative. Delete the old content of the folder before you upload a new version: most files have a new name after a change. The server has to send files `*.js` as JavaScript, as all usual ones do.

If you changed `models.json` on the server, make the same change in `web/public/models.json` before you build, or the upload undoes it.

The build writes `licences.txt` into the site, with the licence of Calcseum, of each library whose code is in it, and of each font whose letters are in it. It stops if one is missing, and also if a font file gets into the site. It takes two paragraphs from the end of `README.md`, like the package for Windows.

**Models**

The build finds each folder below `web/models`; there is no list. A folder has a file `model.json` with the name, the year, the author, and the version, and a file `index.ts` with the rest, see `web/src/model.ts`. The build stops if the author or the version is missing. Raise the version when you change the model. The browser loads the second part only when the user chooses the model. To leave out a built-in model, remove its folder and build again.

**External models**

The file `web/public/models.json` lists the models that come from other servers. The build copies it into the site, and the site reads it at each visit. So a change of `models.json` on the web server works at once, without a new build. The shipped list has the HP-35, with which the site starts at the first visit, the MG-880, the HP 48GX, the EL-531TH, the CFX-400, and the TI-30X Plus. Without the entry of the HP-35, the site starts with the first model by name. Make each change in the repository too.

```json
{
  "ownServers": ["https://calcseum-models.emaginasion.com"],
  "models": [
    {
      "name": "Example",
      "year": "2026",
      "author": "Ada",
      "url": "https://calcseum-models.emaginasion.com/example/",
      "width": 300,
      "height": 400,
      "startHeight": 500
    }
  ]
}
```

- `ownServers` are the servers of the owner. For all others, the site asks before it loads something.
- `author` is only for the menu and can be left out. The label shows the author and the version that the model itself reports, and the address of this list. `width` and `height` are the proportions, and `startHeight` is the largest height in CSS pixels. `year` is a text.
- The address has to begin with `https` and must not be on the origin of the site itself. `http` works only for `localhost` and `127.0.0.1`, and only while the site runs there too, for example with `npm run dev`.
- The site leaves out a faulty entry, and one whose name is taken, without a message. If the file is missing or no valid JSON, only the built-in models remain. So check the menu after a change.

The repository [calcseum-models](https://github.com/dmaginas/calcseum-models) has the models themselves, its own build, and the [guide](https://github.com/dmaginas/calcseum-models/blob/main/docs/guide.md) with the messages between site and model. Its tests need this repository in the folder beside it. On GitHub they use the branch `main` of this one, so push this repository first if both change. The messages are in `web/src/messages.ts`; other authors depend on them, so change them only in a way that old models still work.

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
| `npm ci` or `npm test` complains about the engine or about unknown syntax | Install Node.js 24 or newer |
| `Executable doesn't exist` in the browser tests | Run `npx playwright install chromium firefox webkit` in the folder `web`; an update of Playwright needs new browsers |
| The site stays empty after a double click on `web/dist/index.html` | Browsers load the code only from a server. Use `npm run preview` |
| An external model is missing in the menu, or its place stays empty | See [When the model does not appear](https://github.com/dmaginas/calcseum-models/blob/main/docs/guide.md#when-the-model-does-not-appear) in the guide |
| `Microsoft Edge was not found` | Only the package needs it. Install Edge |
