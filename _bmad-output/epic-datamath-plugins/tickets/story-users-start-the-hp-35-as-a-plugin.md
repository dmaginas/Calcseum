---
id: 1
type: story
title: "Users start the HP-35 as a plugin"
parent: epic-datamath-plugins
covers: [REQ-01, REQ-02, REQ-03, REQ-04, REQ-05, REQ-06, REQ-07, REQ-08, REQ-09, REQ-21]
invariants: [INV-1, INV-3, INV-4]
context: [_bmad-output/epic-hp35-simulator/hp35-behaviour.md, _bmad-output/epic-hp35-simulator/hp35-look.md]
after: []
refined: true
hitl: false
risk: medium
---

# Users start the HP-35 as a plugin

## Description

The app loads its models from the folder plugins, and the HP-35 is the first of them, unchanged in look and behaviour. Context menu and command line choose the model, and the package contains the plugin.

## Requirements

- **REQ-01 — Plugins:** WHEN the app starts, the app shall offer each calculator model that it finds in the folder `plugins` beside the executable.
- **REQ-02 — Defective plugin:** IF a plugin cannot be loaded, THEN the app shall offer the remaining models.
- **REQ-03 — No plugin:** IF the app finds no model, THEN the app shall show a message that names the folder `plugins`, and end.
- **REQ-04 — Switch by menu:** WHEN the user chooses a model in the context menu, the app shall show it, switched on, in place of another current one.
- **REQ-05 — Start with a model:** WHEN the command line contains `--model` and the name of a model, the app shall start with this model.
- **REQ-06 — Unknown model:** IF the name after `--model` is missing or unknown, THEN the app shall show a message with the available names, and end.
- **REQ-07 — Last model:** WHEN the app starts without `--model`, the app shall show the model shown last, or the HP-35 at the first start.
- **REQ-08 — HP-35 unchanged:** The HP-35 plugin shall behave and look as REQ-01 to REQ-15 and REQ-17 to REQ-20 of epic-hp35-simulator demand.
- **REQ-09 — Package:** The package script shall create a zip file that runs on Windows without an installed .NET and contains the app and all plugins.
- **REQ-21 — Only the calculator:** Each model shall appear and be moved, scaled, minimized, and closed as REQ-19 and REQ-20 of epic-hp35-simulator demand.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: The HP-35 engine, its look, and its computer keyboard.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-01 | A plugin with a test model lies in `plugins` | The menu offers the test model without a change to the app | Automated test |
| REQ-02 | A damaged file lies beside the HP-35 plugin | The app starts and offers the HP-35 | Automated test |
| REQ-03 | The folder `plugins` is empty or missing | A message names the folder `plugins`; then the app ends | Automated test; once by hand in the package |
| REQ-04 | `5 STO` on the HP-35, then change to the test model and back, then RCL | Each model takes the place of the other; `0.` after RCL | Automated test |
| REQ-05 | `--model HP-35`, while the test model was shown last | The HP-35 appears | Automated test |
| REQ-06 | `--model X`; `--model` without a name | A message lists the available names; then the app ends | Automated test |
| REQ-07 | First start; start after the test model was shown last | HP-35; test model | Automated test |
| REQ-08 | All tests of epic-hp35-simulator | They pass with unchanged expected values | Automated test |
| REQ-09 | Unpacked zip file, no installed .NET used | `Calcseum.exe` opens the HP-35 from the folder `plugins` | Package script; start of the package |
| REQ-21 | Drag, Ctrl and wheel, Reset size, Minimize, Close, click beside the outline | As on the HP-35 before, with the HP-35 and with a test model of another outline | Automated test; check of the real window |
| REQ-05, REQ-07 | `--model hp-35`; the last model or the HP-35 is missing | The HP-35 appears; the first model by name appears | Automated test |
| REQ-04 | Open the menu; choose the current model | The current model is marked; its display stays | Automated test |
| REQ-01, REQ-05, REQ-09 | README | It explains the menu, `--model`, the content of the package, and to use only trusted plugins | Review |
| INV-1 | The files of the story | No ROM, scan, photo, or emulator code | Review |
| INV-3 | The engine tests | They run without a user interface | Automated test |
| INV-4 | The project of the app | It has no reference to a model and no name of a model except the start model of REQ-07 | Automated test of the references; review |

Verify: In the package, the HP-35 works as before; without its plugin file the app shows a message; `--model HP-35` starts it and `--model X` lists the available names.

## References

- parent — _bmad-output/epic-datamath-plugins/epic-datamath-plugins.md, section Requirements
- behaviour — _bmad-output/epic-hp35-simulator/hp35-behaviour.md
- look — _bmad-output/epic-hp35-simulator/hp35-look.md
- first model — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md, REQ-01 to REQ-20

## Notes

- The package contains only the HP-35 plugin until story 2 adds the Datamath. The package script takes all plugins, so that story 2 needs no change to it.
- The test model exists only in the tests and never in the package.
