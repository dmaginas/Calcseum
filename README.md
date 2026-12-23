# Calcseum

One app for several real pocket calculators. Each model has its own display, its own keys, and its own way of calculating, and you switch between them.

> Status: early development. The HP-35 is complete: it looks like the original, has its switch and all of its 35 keys, and starts from a package without an installed .NET. It is the first plugin of the app. The second one, the Texas Instruments Datamath II, is complete too: it calculates and looks like the original, with its switch and all of its 19 keys.

The HP-35 from 1972 is a simulator. It behaves like the original (stack, keys, display format, errors) but calculates with modern mathematics, so the last digits can differ. The Datamath II (TI-2500 II) from 1974 is a simulator too, with 8 digits that are cut and not rounded, constants, and percent. More models follow later, some of them as emulators that need a ROM of your own. This repository contains no ROMs.

| Path | Content |
|---|---|
| [src/Calcseum.App](src/Calcseum.App) | The app: it finds the models, shows one of them, and knows none of them |
| [src/Calcseum.Plugins](src/Calcseum.Plugins) | What a model has to offer to the app |
| [src/Calcseum.Hp35.Plugin](src/Calcseum.Hp35.Plugin) | The HP-35 as a plugin: drawing, keys, and computer keyboard |
| [src/Calcseum.Hp35](src/Calcseum.Hp35) | The engine of the HP-35 without a user interface |
| [src/Calcseum.Datamath.Plugin](src/Calcseum.Datamath.Plugin) | The Datamath II as a plugin: drawing, keys, and computer keyboard |
| [src/Calcseum.Datamath](src/Calcseum.Datamath) | The engine of the Datamath II without a user interface |
| [tests](tests) | Tests of all parts; each behaviour names its source. `Calcseum.Test.Plugin` is a model only for the tests |
| [_bmad-output/forge-calculator-models](_bmad-output/forge-calculator-models/forge-calculator-models.md) | What is decided, what was rejected, and what is still open |
| [docs/vision](docs/vision/Technical_Concept_Universal_Calculator_CEP.md) | Long-term technical concept, with the [German original](docs/vision/Technisches_Konzept_Universal_Calculator_CEP.md); not the scope of the first version |

## Build and run

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```sh
dotnet build Calcseum.slnx
dotnet test Calcseum.slnx
dotnet run --project src/Calcseum.App
```

The build puts each project `src/*.Plugin` into its own subfolder of `plugins` beside the app, for example `plugins/hp-35`. A new model needs no change to the app. Its project names the subfolder in the property `PluginFolder`: the name of the model in lower case. Without this property the build stops.

## Use

Right-click the calculator to choose a model; the menu marks the current one. A model that you choose is switched on and has no earlier numbers. The app starts with the model shown last, at the first start with the HP-35. `--model` on the command line chooses another one, in upper or lower case:

```sh
Calcseum.exe --model HP-35
Calcseum.exe --model TI-Datamath
```

If there is no model with this name, a message lists the available ones.

Only the calculator is visible, without a window around it. Drag its case to move it, turn the mouse wheel with Ctrl to change its size, and right-click it to reset the size, minimize, or close it.

### HP-35

The switch at the top left turns the HP-35 off and on. It is on when the app starts. Switching it off clears the stack and the memory. It does not close the app.

The mouse presses all keys. These also work on the computer keyboard:

| Computer keyboard | Calculator key |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | decimal point |
| + − * / | + − × ÷ |
| Enter | ENTER↑ |
| Backspace | CLx |
| Delete | CLR |
| E | EEX |
| N | CHS |
| P | π |

### TI-Datamath

The small slider in the left edge of the case, near the top, turns the Datamath off and on: up is on. It is on when the model appears. While it is off, the display is dark and the keys do nothing. Switching it on again starts with `0.` and without earlier numbers.

C clears everything, CE only the number that you are typing. If a result is too large or a divisor is zero, a C appears at the left end of the display, or an E for a negative number. Then only C and CE work; CE removes the sign and keeps the number.

The mouse presses all keys. All of them also work on the computer keyboard:

| Computer keyboard | Calculator key |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | decimal point |
| + − * / | + − × ÷ |
| % | % |
| Enter or = | = |
| Backspace | CE |
| Delete | C |

## Package for Windows

```sh
powershell -ExecutionPolicy Bypass -File scripts/package.ps1
```

This creates `artifacts/Calcseum-win-x64.zip` with `Calcseum.exe`, the folder `plugins` with one subfolder for each model, and the licences of the parts inside. The app runs on Windows x64 without an installed .NET. Keep `plugins` beside `Calcseum.exe`: the app looks for its models only there. `Calcseum.exe` is not signed, so Windows can show a warning at the first start.

All files of a model are in its subfolder: `plugins/hp-35` or `plugins/ti-datamath`. To remove a model, close the app and delete its subfolder. To add one, put its subfolder into `plugins`. You can rename a subfolder; the name in the menu comes from the plugin. The app ignores libraries that are directly in `plugins` or deeper than one subfolder.

Plugins are programs that run with the same rights as the app. Put only plugins that you trust into the folder.

## License

[MIT](LICENSE) © 2026 Dimos Maginas.

The fonts Arimo and Tinos are under the [SIL Open Font License](src/Calcseum.Hp35.Plugin/Assets/Fonts/Arimo-OFL.txt). [licenses](licenses) contains the licences of the libraries that do not bring their own file.

Calcseum is an independent project and is not connected with any calculator manufacturer. Product names belong to their owners.
