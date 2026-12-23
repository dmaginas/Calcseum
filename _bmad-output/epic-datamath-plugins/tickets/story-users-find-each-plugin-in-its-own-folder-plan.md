---
title: 'Users find each plugin in its own folder'
type: feature
ticket: '4'
created: '2026-12-23'
status: built
baseline_revision: '62304b7c5754424c1937c79b61119e251248bf5c'
route: 'full'
route_source: 'auto'
risk: 'low'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: []
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-01, REQ-02, REQ-03, REQ-09, REQ-23, INV-1, INV-4

**Problem:** The libraries of all plugins lie together in `plugins`. The user cannot see which files belong to a model and cannot remove one model as a whole.

**Approach:** Each plugin project names its folder. Build and package put its libraries into `plugins/<folder>`, and the app looks for plugins only in these subfolders.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM, scan, photo, or emulator code in the repository.
- INV-4: app and package script contain no name of a model or of its folder, except the start model of REQ-07.
- Decided: the folder has the name of the model in lower case, `hp-35` and `ti-datamath`; the app does not check it.
- Decided: libraries directly in `plugins` are ignored without a message.
- Expected values of existing tests stay; only where the tests put or find plugin files changes.

**Never:**
- A change to look or behaviour of a model, the plugin interface, the menu, `--model`, or the file with the last model.
- A load context for each plugin, a manifest file, or a search deeper than one level.
- Deleting files that stay from an older package or build.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-23 | Build | output folder of the app | `hp-35` and `ti-datamath`, each with exactly the two libraries of its own model | none |
| REQ-01 | Two subfolders | HP-35 and test model | both offered | none |
| REQ-23 | Folder removed | only one of the two is left | only this model | none |
| REQ-23 | Folder renamed | `hp-35` is now `my calculator` | `HP-35` is offered | none |
| REQ-23 | Wrong level | a plugin directly in `plugins`, or two levels below | not offered | ignored |
| REQ-02 | Defective subfolders | damaged library; empty; without a plugin | the remaining models | skipped |
| REQ-01 | Same model twice | in two subfolders | offered once | first folder by name counts |
| REQ-03 | No model | `plugins` missing, empty, or with libraries only directly in it | message names `plugins`, then end | none |
| REQ-23 | Project without a folder name | build | stops and names the project | build error |
| REQ-09 | Package | unpacked zip file, no installed .NET used | both models start with `--model`; no library directly in `plugins` | the script stops |

</frozen-after-approval>

## Code Map

- `src/Calcseum.App/PluginFolder.cs` -- `LoadModels` takes `*.Plugin.dll` directly from the folder; it has to go through the subfolders by name. A subfolder that cannot be read is skipped like a defective plugin
- `src/Calcseum.App/Calcseum.App.csproj` -- target `AddPlugins`; `BuiltPlugin` are the outputs of all `src/*.Plugin` projects
- `src/Calcseum.Hp35.Plugin/*.csproj`, `src/Calcseum.Datamath.Plugin/*.csproj` -- get the folder name
- `src/Calcseum.App/StartWindow.cs` -- the message already names the folder; do not change
- `scripts/package.ps1` -- the check at the end allows `plugins/*.dll` only one level deep
- `tests/Calcseum.App.Tests/TemporaryFolder.cs` -- `WithHp35`, `AddTestPlugin`, and `Write` put files directly into the folder; `StartTests.cs` uses them
- `tests/Calcseum.Datamath.Plugin.Tests/DatamathWindowTests.cs` -- `AppFindsAndStartsTheModel` uses the real output folder; do not change
- `README.md`, `CLAUDE.md` (Scope), `_bmad-output/forge-calculator-models/forge-calculator-models.md` (Locked) -- each says "in the folder `plugins`"

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.App/PluginFolder.cs` -- load from each direct subfolder -- the core
- [x] `Directory.Build.targets`, `src/Calcseum.App/Calcseum.App.csproj`, both plugin projects -- folder name in the project of the plugin, handed to the app by the build -- build and publish
- [x] `scripts/package.ps1` -- check for one folder for each plugin and none directly in `plugins` -- the package
- [x] `tests/Calcseum.App.Tests/` -- the matrix; the helper puts each plugin into a subfolder -- proof
- [x] `README.md`, `CLAUDE.md`, `forge-calculator-models.md` -- one folder for each plugin, how to remove a model, which folder name a new plugin gets -- documentation

**Acceptance Criteria:**
- REQ-23: WHEN the user deletes `plugins/ti-datamath` in the unpacked package, the app shall offer only the HP-35.
- REQ-09: WHEN `scripts/package.ps1` ends, the zip file shall contain `Calcseum.exe`, `licenses`, and one subfolder of `plugins` for each project `src/*.Plugin`.

## Implementation Notes

- Outside the code map: the comment of `ICalculatorModel` names the subfolders now (the interface is unchanged), and `TestModel` is no longer sealed, so that a test can build a second library with the same model name.
- The test for a subfolder that cannot be read creates a junction and so needs Windows, as the package does.
- Two plugins with the same `PluginFolder` are noticed only by the package script.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): medium 0, low 1, false 0, maybe-false 0.

| Finding | Verdict | Route and evidence |
|---|---|---|
| The test of the build does not check for libraries directly in `plugins` | low | patch: the comment of the test says that only the package script checks it; old files may stay there after an incremental build, and the app ignores them |

## Design Notes

Tried on 2026-12-23 in a copy outside the repository; build and publish gave the right folders:

- The plugin project sets the property `PluginFolder`. `Directory.Build.targets` adds it with an `ItemDefinitionGroup` as metadata to `TargetPathWithTargetPlatformMoniker`, so that it arrives at the `BuiltPlugin` items of the app.
- `AddPlugins` uses it in `Link="plugins\<folder>\<file>"` and has an `Error` for a `BuiltPlugin` without it.
- Old files directly in `bin/**/plugins` stay after an incremental build. The app ignores them, and the package script starts with empty folders.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: no warnings
- `dotnet test tests/<project>` for all five test projects, in parallel with `--no-build` -- expected: all pass
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: both subfolders in the zip file

**Manual checks:**
- Unpacked package: both models start; after deleting one folder only the other one is offered.
- Build with an empty `PluginFolder` in a copy: it stops and names the project.
