---
title: 'Authors write a calculator outside of the repository'
type: feature
ticket: '2'
created: '2026-12-24'
status: built
baseline_revision: 'aa802610c9ccdabbbd8511faf22beb0ecd8589b4'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-publication-readiness/tickets/story-authors-write-a-calculator-outside-of-the-repository.md', '_bmad-output/forge-calculator-models/forge-calculator-models.md', 'CLAUDE.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-10, REQ-11, REQ-12, REQ-13, REQ-14, REQ-15, REQ-24, REQ-25, INV-1, INV-3

**Problem:** Others can write a plugin only inside of this repository, because the package does not bring the interface and no document explains it.

**Approach:** The package brings the interface library and a guide as Markdown and PDF. The guide leads from an empty folder to a working example, and tests build the example from the text of the guide.

## Boundaries & Constraints

**Always:**
- INV-1: the repository stays private. INV-3: the app contains no code for a specific model.
- The guide is `docs/plugin-guide.md`, in English, the only source. The PDF file is made from it at each run of the package script and is not in Git.
- `plugin-interface` in the zip file holds `Calcseum.Plugins.dll`, `Calcseum.Plugins.xml`, `plugin-guide.md`, and `plugin-guide.pdf`.
- The example is called "Example": digits, point, the four basic operations, equals, and C, by mouse and computer keyboard, with an error for a division by zero. Its name and drawing imitate no real calculator.
- The guide describes Windows and names Linux and macOS as not tried with a package.
- Each statement about a fault is tried, not assumed.

**Never:**
- New or changed members of the interface, another way of finding or skipping plugins, a change to a model, a message in the app for a skipped plugin.
- A package on nuget.org, a template for `dotnet new`, `CONTRIBUTING.md`, settings on GitHub (story 3).
- A second copy of the example's source in the repository.
- Tools for the PDF file in the package of the app.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-10, REQ-25 | Package | `scripts/package.ps1` | The zip file holds the four files in `plugin-interface` | The script stops if one is missing |
| REQ-10 | Unpacked app | With and without `plugin-interface` | The same models | - |
| REQ-10 | Documentation | A public member without a comment | The build fails | - |
| REQ-11, REQ-13, REQ-24 | Example | Files of the guide in an empty folder outside of the repository | It builds, and no library of the app is in its output | - |
| REQ-13 | Calculation | `12 + 3 =` by mouse, and by keyboard | 15 | - |
| REQ-13 | Division by zero | `1 / 0 =` | The example shows an error, and C clears it | The app keeps running |
| REQ-12 | Guide against code | Members of the interface, versions of .NET and Avalonia | The guide names all of them | The test fails |
| REQ-14 | Skipped plugin | Each listed fault | The app skips it; the other models still load | The described way shows the cause |
| REQ-14 | Ended app | An exception in each listed member | The app ends | The described way shows the cause |
| REQ-25 | No PDF tool | Edge is not found, or makes no file | The script stops with an error | - |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Plugins/` -- `ICalculatorModel`, `CalculatorView`, `ISoundSource`. `ReleaseComputerKey` has no comment. `Directory.Build.props` treats warnings as errors, so `GenerateDocumentationFile` in this project alone makes a missing comment fail the build.
- `src/Calcseum.App/PluginFolder.cs` -- the only rules for finding: `*.Plugin.dll` directly in a subfolder of `plugins`; class, not abstract, with `ICalculatorModel` and a constructor without parameters; an exception while loading or creating, or an empty `Name`, skips silently; of two equal names (case ignored) the first subfolder counts. `Assembly.LoadFrom`: two libraries with the same assembly name in two subfolders can collide; try it before the guide says something. Do not change.
- `src/Calcseum.App/MainWindow.axaml.cs`, `StartWindow.cs`, `WindowOutline.cs` -- when each member is used. Nothing catches exceptions there. `DrawingSize` gives the proportions, `StartHeight` also the limits of the size, the view gets `Width` and `Height`. The left mouse button moves the window unless the view handles the click.
- `src/Calcseum.App/Calcseum.App.csproj` -- Avalonia 12.2.2; `Directory.Build.props` -- `net10.0`.
- `src/Calcseum.Datamath.Plugin/` -- the smallest real plugin; how the project leaves out libraries (`ExcludeAssets="runtime"`, `Private="false"`).
- `scripts/package.ps1` -- fills `$package`, then checks the zip file. Its check for unexpected programs allows only `Calcseum.exe` and `plugins/*/*.dll`; allow exactly `plugin-interface/Calcseum.Plugins.dll`. Pattern for early checks: the paragraphs of the README at the top.
- `tests/Calcseum.App.Tests/` -- `StartTests.cs`, `TemporaryFolder.cs`, `WindowTests.cs`; `tests/Calcseum.Test.Plugin` is a model for tests. `WindowDriver` opens a window with given models and clicks controls.
- `README.md` -- "Building" (new model), the paragraph about the package, and the paragraph "Plugins are programs ..." need the link to the guide.
- Tried on 2026-12-24: a project outside of the repository with `<Reference Include="Calcseum.Plugins"><HintPath>` and `<Private>false</Private>`, and Avalonia 12.2.2 with `ExcludeAssets="runtime"`, runs in the packaged app. An exception in `CreateView` ends the app; the text appears in the error output when the app is started from a shell with redirected output.

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.Plugins/` -- documentation file on, missing comments added -- REQ-10
- [x] `tests/Calcseum.App.Tests/GuideTests.cs` -- read the files from the guide, build them in a temporary folder outside of the repository, load, click, type; compare members and versions; each fault that skips a plugin -- tests first
- [x] `docs/plugin-guide.md` -- the guide with the complete example -- REQ-11 to REQ-15, REQ-24
- [x] `scripts/guide-to-html.cs` -- a C# file for `dotnet run` that turns Markdown into one HTML file with print styles, with Markdig -- REQ-25
- [x] `scripts/package.ps1` -- fill `plugin-interface`, print the HTML file to PDF with Edge without a window, check the four files -- REQ-10, REQ-25
- [x] `README.md` -- link to the guide, content of the package

**Acceptance Criteria:**
- REQ-12: The guide shall say for each member of the interface when the app uses it and what it expects.
- REQ-14: The guide shall give a way to see the cause of a skipped plugin and of an ended app, without a change to the app.
- REQ-15: The guide shall state the place outside of the repository, the responsibility of the author, and the rights of a plugin.
- REQ-25: The PDF file shall show the whole guide, with no line of code cut off at the edge of a page.

## Implementation Notes

- The owner approved the story with its assumptions on 2026-12-24 and asked for the build without a stop at the plan unless a decision is open. None is open.

## Plan Change Log

## Review Triage Log

Pass 1, 2026-12-24: 7 medium, 2 low, 0 false. All are patches.

| Finding | Verdict | Route | Evidence |
| --- | --- | --- | --- |
| The test for an exception in `Outline` calls the member itself | medium | patch | The theory evaluates `failing.Outline` in the test, so it passes even if the app catches it |
| `Outline` "Only on Windows" is wrong | low | patch | `ApplyOutline` evaluates the argument on each system; only the cut is for Windows |
| The guide does not say that a null `Outline` ends the app | medium | patch | `CreatePolygon` reads `outline.Bounds` without a check |
| After a new library name, the old library stays active | medium | patch | The commands only add files; the loader takes each `*.Plugin.dll` in order of names |
| `Copy-Item *.dll` leaves out `runtimes` of a package | medium | patch | The command copies only the top folder |
| `dotnet run file.cs` depends on the current folder | medium | patch | Tried: with a project in the current folder, that project runs; `--file` avoids it |
| The script can read the PDF file too early, and leaves a hanging Edge | medium | patch | The loop ends when the path exists; nothing stops the process |
| Typing `c` does nothing in the example, and the guide does not name the keys | medium | patch | `FindCharacter` returns `c`, `_buttons` holds `C` |
| `CreateView` is not called for the model that is already shown | low | patch | `SwitchTo` returns at once for the same model |

## Design Notes

Each file of the example stands in the guide as one code block with its file name in a fixed form directly before it, so that the tests can find it. Shell commands and fragments have another form.

Edge is part of Windows 10 and 11 and makes the PDF file without a new program. Use an own profile folder in `artifacts`, so an open Edge does not disturb the run, and wait for the file. Markdig is only used by the script; nothing of it gets into the package.

A test that builds the example needs the .NET SDK and the restored Avalonia package, like the build of the app. The temporary folder lies outside of the repository, so that `Directory.Build.props` does not help the example.

## Verification

**Commands:**
- `dotnet test tests/Calcseum.App.Tests` -- expected: all pass
- `dotnet test Calcseum.slnx` -- expected: all pass
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: a zip file with the four files; the script stops when one is missing or Edge is not found

**Manual checks:**
- Follow the guide word by word in an empty folder with only the unpacked zip file; the example appears in the menu of the packaged app and calculates.
- Look at each page of the PDF file; its text holds each heading and the whole source of the example.
- Put the files of the user in `%LOCALAPPDATA%\Calcseum` back after each run of the packaged app.
