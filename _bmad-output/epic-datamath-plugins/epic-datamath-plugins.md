---
type: epic
status: done
title: "Users switch between an HP-35 and a Datamath"
okrs: []
invariants: ["INV-1", "INV-2", "INV-3", "INV-4"]
sources: ["_bmad-output/forge-calculator-models/forge-calculator-models.md"]
companions: ["_bmad-output/epic-datamath-plugins/datamath-behaviour.md"]
after: []
refined: true
risk: medium
---

# Users switch between an HP-35 and a Datamath

## Description

Calcseum gets its second model, the Texas Instruments Datamath II (TI-2500 II) from 1974, and a plugin system. Each model is a plugin beside the app, the HP-35 included. A new model needs no change to the app.

## Outcome

The user switches between the HP-35 and the Datamath by a right-click and gets the displays of the original manual on both.

## Invariants

- **INV-1 — No foreign material:** The repository shall contain no ROM, no scan of a manual, no photo of an original, and no code of an emulator.
- **INV-2 — Sourced tests:** Each test case for Datamath behaviour shall name its source from datamath-behaviour.md.
- **INV-3 — Engine without UI:** Each engine shall run without a user interface and without global state.
- **INV-4 — Neutral app:** The app shall contain no code for a specific model, except the name of the start model in REQ-07.

## Requirements

<!-- The details of REQ-10 to REQ-19 are in datamath-behaviour.md. -->

- **REQ-01 — Plugins:** WHEN the app starts, the app shall offer each calculator model that it finds in the folder `plugins` beside the executable.
- **REQ-02 — Defective plugin:** IF a plugin cannot be loaded, THEN the app shall offer the remaining models.
- **REQ-03 — No plugin:** IF the app finds no model, THEN the app shall show a message that names the folder `plugins`, and end.
- **REQ-04 — Switch by menu:** WHEN the user chooses a model in the context menu, the app shall show it, switched on, in place of another current one.
- **REQ-05 — Start with a model:** WHEN the command line contains `--model` and the name of a model, the app shall start with this model.
- **REQ-06 — Unknown model:** IF the name after `--model` is missing or unknown, THEN the app shall show a message with the available names, and end.
- **REQ-07 — Last model:** WHEN the app starts without `--model`, the app shall show the model shown last, or the HP-35 at the first start.
- **REQ-08 — HP-35 unchanged:** The HP-35 plugin shall behave and look as REQ-01 to REQ-15 and REQ-17 to REQ-20 of epic-hp35-simulator demand.
- **REQ-09 — Package:** The package script shall create a zip file that runs on Windows without an installed .NET and contains the app and all plugins.
- **REQ-10 — Number entry:** WHEN the user presses digit or decimal point keys, the Datamath shall build the number as the section Entry describes.
- **REQ-11 — Chain calculation:** WHEN the user presses +, −, ×, ÷, or =, the Datamath shall calculate in the order of the keys.
- **REQ-12 — Eight digits:** The Datamath shall cut results to 8 digits without rounding.
- **REQ-13 — Constant:** WHEN the user presses = or an operation again, the Datamath shall calculate as the section Constant describes.
- **REQ-14 — Percent:** WHEN the user presses %, the Datamath shall calculate as the section Percent describes.
- **REQ-15 — Clearing:** WHEN the user presses C or CE, the Datamath shall clear what the section Clearing describes.
- **REQ-16 — Overflow:** IF a result has more than 8 integer digits or a divisor is zero, THEN the Datamath shall act as the section Overflow describes.
- **REQ-17 — Display:** The Datamath shall format each number as the section Display describes.
- **REQ-18 — Power switch:** WHILE its switch is OFF, the Datamath shall show a dark display and ignore all keys.
- **REQ-22 — Power on:** WHEN the user moves its switch to ON, the Datamath shall start with `0.` and without earlier numbers.
- **REQ-19 — Keyboard:** WHEN the user presses a key of the section Computer keyboard, the app shall press the matching key of the Datamath.
- **REQ-20 — Look:** The app shall show the Datamath as a vector drawing true to scale, measured from reference photos, without the logo of the manufacturer.
- **REQ-21 — Only the calculator:** Each model shall appear and be moved, scaled, minimized, and closed as REQ-19 and REQ-20 of epic-hp35-simulator demand.
- **REQ-23 — Own folder:** The app shall load each plugin from its own subfolder of `plugins`, for example `plugins/hp-35`.

## Story Coverage Matrix

| Story | Chunky Vertical Slice | Requirements Covered | Binding Invariants | OKRs Moved |
| --- | --- | --- | --- | --- |
| **S1** | The HP-35 becomes a plugin; menu, command line, and package | REQ-01, REQ-02, REQ-03, REQ-04, REQ-05, REQ-06, REQ-07, REQ-08, REQ-09, REQ-21 | INV-1, INV-3, INV-4 | none |
| **S2** | The Datamath calculates, as a plugin with a plain drawing | REQ-10, REQ-11, REQ-12, REQ-13, REQ-14, REQ-15, REQ-16, REQ-17 | INV-1, INV-2, INV-3, INV-4 | none |
| **S3** | The Datamath looks like the original, with switch and computer keyboard | REQ-04, REQ-09, REQ-18, REQ-19, REQ-20, REQ-21, REQ-22 | INV-1, INV-2, INV-4 | none |
| **S4** | Each plugin has its own subfolder, in the build and in the package | REQ-01, REQ-02, REQ-03, REQ-09, REQ-23 | INV-1, INV-4 | none |

## Done when

- Every example in datamath-behaviour.md passes as an automated test with its source.
- All tests of epic-hp35-simulator still pass.
- The user switches between both models in the packaged app, and `--model HP-35` and `--model TI-Datamath` start the named model.
- The app without the Datamath plugin starts and offers only the HP-35.
- The user works through manual pages 7 to 18 on the Datamath and finds the printed displays.

## Boundaries

- Non-goal: the protocol CEP, worker processes, and plugins in languages other than .NET.
- Non-goal: downloading, installing, or signing plugins. Plugins run with the rights of the app, so the README says to use only trusted ones.
- Non-goal: several calculators in one app. Two calculators are two starts of the app.
- Non-goal: a stable plugin interface for others; it may change with each model.
- Non-goal: keeping the numbers of a model when the user switches; it behaves like switching the calculator off.
- Non-goal: other variants of the Datamath, the battery, the charger, and the dim display.

## References

- idea — _bmad-output/forge-calculator-models/forge-calculator-models.md, section Locked
- behaviour — _bmad-output/epic-datamath-plugins/datamath-behaviour.md
- first model — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md
- manual — http://www.datamath.net/Manuals/TI-2500-II_US.pdf

## Notes

- Decision: 2026-12-23, The user wants the plugin system now, as .NET libraries in a folder beside the app, loaded in the same process. CEP with worker processes stays the long-term vision.
- Decision: 2026-12-23, The second model is the Datamath. The variant is the TI-2500 II, because its manual and photos exist and its chip belongs to the family of the emulator.
- Decision: 2026-12-23, A right-click switches the model. `--model HP-35` and `--model TI-Datamath` choose it on the command line.
- Decision: 2026-12-23, The retrospective of epic-hp35-simulator is skipped.
- Decision: 2026-12-23, REQ-09 replaces REQ-16 of epic-hp35-simulator ("one executable"), because plugins are files of their own.
- Decision: 2026-12-23, The power switch, on the left side of the original, is drawn as a small slider at the left edge of the case, and it is ON when the model appears.
- Decision: 2026-12-23, The plate shows "Calcseum" in place of the Texas logo and "II" in place of "Datamath II", as the HP-35 shows only "35".
- Decision: 2026-12-23, The user approved the start without `--model`, the message for an unknown name, the handling of defective and missing plugins, and the loss of the numbers when the model changes (REQ-02 to REQ-07).
- Decision: 2026-12-23, The user wants each plugin in its own subfolder of `plugins`, for example `plugins/hp-35`. This is story 4, after the three others; until then all plugins lie directly in `plugins`.
- Decision: 2026-12-23, The folder of a plugin has the name of its model in lower case, `hp-35` and `ti-datamath`; the app does not check it. Libraries directly in `plugins` are ignored without a message.
- Decision: 2026-12-23, The order of the stories: the plugin system comes first with the HP-35, whose tests show that nothing broke; the Datamath needs it; its look needs its keys.
- Decision: 2026-12-23, The app stores the name of the last model in a small file in the user's profile. If this model or the HP-35 is missing, it shows the first model by name.
- Decision: 2026-12-23, `--model` ignores upper and lower case. The menu marks the current model, and choosing it again changes nothing.
- Decision: 2026-12-23, The user checked the Datamath by hand (look, window, manual pages 7 to 18), found everything in order, closed the epic, and skipped its retrospective.
