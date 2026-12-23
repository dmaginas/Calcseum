---
id: 4
type: story
title: "Users find each plugin in its own folder"
parent: epic-datamath-plugins
covers: [REQ-01, REQ-02, REQ-03, REQ-09, REQ-23]
invariants: [INV-1, INV-4]
context: []
after: [3]
refined: true
hitl: false
risk: low
---

# Users find each plugin in its own folder

## Description

Each plugin lies with all of its files in its own subfolder of plugins, for example plugins/hp-35. Removing this folder removes the model.

## Requirements

- **REQ-23 — Own folder:** The app shall load each plugin from its own subfolder of `plugins`, for example `plugins/hp-35`.
- **REQ-01 — Plugins:** WHEN the app starts, the app shall offer each calculator model that it finds in the folder `plugins` beside the executable.
- **REQ-02 — Defective plugin:** IF a plugin cannot be loaded, THEN the app shall offer the remaining models.
- **REQ-03 — No plugin:** IF the app finds no model, THEN the app shall show a message that names the folder `plugins`, and end.
- **REQ-09 — Package:** The package script shall create a zip file that runs on Windows without an installed .NET and contains the app and all plugins.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-4` (Neutral app)
- Must not change: Look and behaviour of both models, the plugin interface, the context menu, `--model`, and the file with the last model.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-23 | The build and the unpacked package | `plugins/hp-35` and `plugins/ti-datamath`, each with the libraries of its own model and of no other; no library directly in `plugins` | Automated test; package script |
| REQ-01 | Two plugins in two subfolders | The menu offers both models | Automated test |
| REQ-23 | One of the two subfolders is deleted | The app offers only the other model | Automated test; once in the package |
| REQ-23 | A subfolder is renamed by the user | The model is offered under its unchanged name | Automated test |
| REQ-23 | A plugin library directly in `plugins`, or two levels below it | It is not loaded | Automated test |
| REQ-02 | A subfolder with a damaged library, an empty one, and one without a plugin | The app offers the remaining models | Automated test |
| REQ-01 | The same model in two subfolders | It is offered once | Automated test |
| REQ-03 | `plugins` is missing, empty, or has only libraries directly in it | A message names the folder `plugins`; then the app ends | Automated test |
| REQ-09 | Unpacked zip file, no installed .NET used | Both models start with `--model` | Package script; start of the package |
| REQ-23 | A new project of a plugin that names no folder | The build stops with a message that says what is missing | Build by hand |
| REQ-23, REQ-09 | README | It explains one folder for each plugin, how to remove a model, and which folder name a new plugin gets | Review |
| INV-4 | The project of the app and the package script | They contain no name of a model or of its folder, except the start model of REQ-07 | Review |
| INV-1 | The files of the story | No ROM, scan, photo, or emulator code | Review |

Verify: The package contains `plugins/hp-35` and `plugins/ti-datamath`; after one of them is deleted, the app offers only the other model.

## References

- parent — _bmad-output/epic-datamath-plugins/epic-datamath-plugins.md, sections Requirements and Notes
- plugin system — _bmad-output/epic-datamath-plugins/tickets/story-users-start-the-hp-35-as-a-plugin.md

## Notes

- Decision: 2026-12-23, The folder has the name of the model in lower case: `hp-35` and `ti-datamath`. The app does not check it; the name in the menu comes from the plugin.
- Decision: 2026-12-23, Libraries directly in `plugins` are ignored without a message. So files that stay from an older package do no harm.
- All tests of the epic keep their expected values. The tests of the plugin folder put their plugins into subfolders.
