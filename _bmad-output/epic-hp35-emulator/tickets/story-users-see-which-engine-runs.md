---
id: 2
type: story
title: "Users see which engine runs"
parent: epic-hp35-emulator
covers: [REQ-05, REQ-06, REQ-15]
invariants: [INV-1, INV-4, INV-5]
context: ["_bmad-output/epic-hp35-emulator/hp35-processor.md"]
after: [1]
refined: true
hitl: false
risk: low
---

# Users see which engine runs

## Description

The context menu names the engine and why a ROM file is not used, and the README explains where the file belongs. The package script refuses to pack a ROM.

## Requirements

- **REQ-05 — Engine shown:** WHEN the user opens the context menu, the app shall show the line that the model supplies about its engine.
- **REQ-06 — Reason shown:** IF the simulator runs because of a missing or invalid ROM file, THEN this line shall name the reason.
- **REQ-15 — Package:** IF the folder to be packed contains a ROM file, THEN the package script shall stop with a message.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-4` (Neutral app), `INV-5` (No source of ROMs)
- Must not change: The other entries of the menu, the look, and the calculation of both models.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-05 | HP-35 with a valid ROM file | `Emulator: rom/hp-35.rom` | Automated test |
| REQ-05 | The Datamath | `Simulator` | Automated test |
| REQ-05 | The line in the menu | It is below the models, grey, and cannot be chosen | Automated test |
| REQ-05 | The user switches the model, or the HP-35 off and on with a new file | The line belongs to the engine that runs now | Automated test |
| REQ-06 | HP-35 without a ROM file | `Simulator: no file rom/hp-35.rom` | Automated test |
| REQ-06 | HP-35 with 767 words | `Simulator: rom/hp-35.rom has 767 words instead of 768` | Automated test |
| REQ-06 | HP-35 with a line that is no word | `Simulator: rom/hp-35.rom, line 5 is not valid`, with the number of the line | Automated test |
| REQ-06 | HP-35 with a file that cannot be read | `Simulator: rom/hp-35.rom cannot be read` | Automated test |
| REQ-15 | A file `*.rom` or a folder `rom` in the folder to be packed | The script stops, names the file, and leaves no zip file | Package script, tried with an invented file |
| REQ-15 | No ROM file | The package is created as before | Package script |
| INV-5 | README | It explains the place and form of the file, that the user needs the right to use it, and names no source | Review |
| INV-4 | The app and the package script | No name of a model; the app does not know ROM files | Review |

Verify: The menu names the emulator with a valid ROM file, and the simulator with the reason when the file is missing or cut short; the package contains no ROM.

## References

- parent — _bmad-output/epic-hp35-emulator/epic-hp35-emulator.md, sections Requirements and Notes
- processor — _bmad-output/epic-hp35-emulator/hp35-processor.md, section ROM file

## Notes

- Decision: 2026-12-23, A missing or invalid ROM file shows no message window.
- Decision: 2026-12-23, The user approved the grey line below the models and the texts in the table Verification.
