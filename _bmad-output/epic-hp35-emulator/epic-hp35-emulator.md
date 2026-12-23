---
type: epic
status: done
title: "Users run the original program of the HP-35"
okrs: []
invariants: ["INV-1", "INV-2", "INV-3", "INV-4", "INV-5"]
sources: ["_bmad-output/forge-calculator-models/forge-calculator-models.md"]
companions: ["_bmad-output/epic-hp35-emulator/hp35-processor.md", "_bmad-output/epic-hp35-simulator/hp35-behaviour.md"]
after: []
refined: true
risk: medium
---

# Users run the original program of the HP-35

## Description

The HP-35 plugin gets an emulator of the original processor. If the user puts a ROM file into the folder of the plugin, the original program runs on it, with its last digits, its bugs, and its speed. Without a ROM the simulator works as before.

## Outcome

The user puts a ROM file beside the HP-35 and gets the displays that the manual of 1972 prints, down to the last digit.

## Invariants

- **INV-1 — No foreign material:** The repository and the package shall contain no ROM, no part of its listing, no scan, and no code of an emulator.
- **INV-2 — Sourced tests:** Each test case for the behaviour of the emulator shall name its source from hp35-processor.md or hp35-behaviour.md.
- **INV-3 — Engine without UI:** The emulator shall run without a user interface, without a clock of its own, and without global state.
- **INV-4 — Neutral app:** The app shall contain no code for a specific model or for ROM files.
- **INV-5 — No source of ROMs:** The app and its documents for users shall not name a place to download ROMs, nor download one.

## Requirements

- **REQ-01 — Processor:** The emulator shall execute the instructions as the section Instructions of hp35-processor.md describes.
- **REQ-02 — ROM found:** WHEN the HP-35 is switched on and `rom/hp-35.rom` in its plugin folder is valid, the HP-35 shall run this program.
- **REQ-03 — No ROM:** IF the ROM file is missing, THEN the HP-35 shall run the simulator.
- **REQ-04 — Invalid ROM:** IF the ROM file is not 768 words in the form of the section ROM file, THEN the HP-35 shall run the simulator.
- **REQ-05 — Engine shown:** WHEN the user opens the context menu, the app shall show the line that the model supplies about its engine.
- **REQ-06 — Reason shown:** IF the simulator runs because of a missing or invalid ROM file, THEN this line shall name the reason.
- **REQ-07 — Speed:** The emulator shall execute 3571 instructions per second of real time.
- **REQ-08 — Keys:** WHEN the user presses and releases a key, the emulator shall receive its code and the time that it is down.
- **REQ-09 — Short press:** IF a key is down for a shorter time than the program needs to notice it, THEN the emulator shall hold it until then.
- **REQ-10 — Display:** The HP-35 shall show the registers A and B as the section Display of hp35-processor.md describes.
- **REQ-11 — Switch:** WHEN the user moves the switch to ON, the emulator shall start as the section Time and start describes.
- **REQ-12 — Original digits:** WHERE a ROM v2 is present, the HP-35 shall show the column Manual of the known deviations in hp35-behaviour.md.
- **REQ-13 — Original bugs:** WHERE a ROM v2 is present, the HP-35 shall show `2.` for `2.02 ln e^x`.
- **REQ-14 — Simulator unchanged:** WHILE the simulator runs, the HP-35 shall behave as epic-hp35-simulator demands.
- **REQ-15 — Package:** IF the folder to be packed contains a ROM file, THEN the package script shall stop with a message.

## Story Coverage Matrix

| Story | Chunky Vertical Slice | Requirements Covered | Binding Invariants | OKRs Moved |
| --- | --- | --- | --- | --- |
| **S1** | The original program calculates in the HP-35, at its own speed | REQ-01, REQ-02, REQ-03, REQ-04, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-12, REQ-13, REQ-14 | INV-1, INV-2, INV-3, INV-4 | none |
| **S2** | The menu names the engine, the package stays free of ROMs, the README explains the ROM file | REQ-05, REQ-06, REQ-15 | INV-1, INV-4, INV-5 | none |

## Done when

- Each instruction has a test with a small program of our own; these tests need no ROM.
- With a ROM v2 on the computer of the user, the examples of hp35-behaviour.md pass with the digits of the manual; without a ROM these tests are reported as skipped.
- With a ROM v2, `2.02 ln e^x` shows `2.`.
- All earlier tests still pass.
- The user works with the HP-35 in the packaged app with a ROM and without one, and the menu names the engine each time.

## Boundaries

- Non-goal: an emulator for the Datamath or another model.
- Non-goal: a choice of the engine or of several ROM versions in the menu; the file decides.
- Non-goal: a selectable speed.
- Non-goal: looking for, checking the origin of, or downloading ROMs.
- Non-goal: other ROM formats.
- Non-goal: a common emulator for the HP-45 and later models.

## References

- idea — _bmad-output/forge-calculator-models/forge-calculator-models.md, section Locked
- processor — _bmad-output/epic-hp35-emulator/hp35-processor.md
- behaviour — _bmad-output/epic-hp35-simulator/hp35-behaviour.md

## Notes

- Decision: 2026-12-23, The HP-35 may have two engines: the emulator with a ROM of the user, the simulator without one. This replaces "exactly one engine" for this model.
- Decision: 2026-12-23, ROMs are not distributed. The user puts the file into the folder of the plugin.
- Decision: 2026-12-23, The file is `plugins/hp-35/rom/hp-35.rom`, read each time the HP-35 is switched on.
- Decision: 2026-12-23, The emulator runs at the speed of the original, so sine takes about half a second.
- Decision: 2026-12-23, The file decides the version of the ROM; there is no choice in the menu.
- Decision: 2026-12-23, A missing or invalid ROM shows no message window; the context menu names the engine and the reason.
- Decision: 2026-12-23, The user supplies only ROM v2, because the virus scanner blocks the download of v4. The emulator of the sources with `?v=2` shows all 11 values of the column Manual (observed on 2026-12-23), so v2 proves REQ-12 and REQ-13.
- Decision: 2026-12-23, The user checked the packaged app with ROM v2 (menu line, the bug of `2.02 ln e^x`, speed, dark display), found everything in order, and the epic was closed. There was no retrospective.
