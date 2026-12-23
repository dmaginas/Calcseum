---
id: 1
type: story
title: "Users calculate with the original program"
parent: epic-hp35-emulator
covers: [REQ-01, REQ-02, REQ-03, REQ-04, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-12, REQ-13, REQ-14]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: ["_bmad-output/epic-hp35-emulator/hp35-processor.md", "_bmad-output/epic-hp35-simulator/hp35-behaviour.md"]
after: []
refined: true
hitl: true
risk: medium
---

# Users calculate with the original program

## Description

With a ROM file in its plugin folder, the HP-35 runs the original program at its original speed; without one the simulator works as before. A person supplies the ROM file for the tests.

## Requirements

- **REQ-01 — Processor:** The emulator shall execute the instructions as the section Instructions of hp35-processor.md describes.
- **REQ-02 — ROM found:** WHEN the HP-35 is switched on and `rom/hp-35.rom` in its plugin folder is valid, the HP-35 shall run this program.
- **REQ-03 — No ROM:** IF the ROM file is missing, THEN the HP-35 shall run the simulator.
- **REQ-04 — Invalid ROM:** IF the ROM file is not 768 words in the form of the section ROM file, THEN the HP-35 shall run the simulator.
- **REQ-07 — Speed:** The emulator shall execute 3571 instructions per second of real time.
- **REQ-08 — Keys:** WHEN the user presses and releases a key, the emulator shall receive its code and the time that it is down.
- **REQ-09 — Short press:** IF a key is down for a shorter time than the program needs to notice it, THEN the emulator shall hold it until then.
- **REQ-10 — Display:** The HP-35 shall show the registers A and B as the section Display of hp35-processor.md describes.
- **REQ-11 — Switch:** WHEN the user moves the switch to ON, the emulator shall start as the section Time and start describes.
- **REQ-12 — Original digits:** WHERE a ROM v2 is present, the HP-35 shall show the column Manual of the known deviations in hp35-behaviour.md.
- **REQ-13 — Original bugs:** WHERE a ROM v2 is present, the HP-35 shall show `2.` for `2.02 ln e^x`.
- **REQ-14 — Simulator unchanged:** WHILE the simulator runs, the HP-35 shall behave as epic-hp35-simulator demands.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: The look of the HP-35, the simulator, the computer keyboard, the app, and the Datamath.

## Verification

Tests with a ROM read it from the folder `roms` in the repository, which Git ignores: `hp-35-v2.rom`. If the file is missing, its tests are reported as skipped.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-01 | A small program of our own for each instruction and each field | The registers, pointer, status bits, carry, and address of hp35-processor.md | Automated test without a ROM |
| REQ-01 | The codes 010, 101, and 110 of the fields | Each belongs to X, MS, or XS so that the examples of the manual are right; recorded in hp35-processor.md | Test with a ROM |
| REQ-02, REQ-11 | A valid file; switch to ON | The emulator runs from address 0; with a real ROM it shows `0.` | Automated test; test with a ROM |
| REQ-02 | The file is put there while the app runs, then OFF and ON | The emulator runs | Automated test |
| REQ-03 | No file, or no folder `rom` | The simulator runs as before | Automated test |
| REQ-04 | 767 or 769 words, a word above 1777, a digit 8, a line without a colon, an empty file, a file that cannot be read | The simulator runs, without a message window | Automated test |
| REQ-07 | One second passes for the emulator | 3571 instructions are executed | Automated test |
| REQ-08 | A key is held | It counts once | Automated test with a program of our own; test with a ROM |
| REQ-09 | A key is pressed and released at once, also during a calculation | It counts once | Test with a ROM |
| REQ-09 | Several keys are pressed quickly one after the other | All count, in their order | Test with a ROM |
| REQ-10 | Registers A and B with digits, mask, point, and signs | The 15 positions of the display | Automated test without a ROM |
| REQ-12 | The examples and known deviations of hp35-behaviour.md with a ROM v2 | The displays of the manual, except for the print simplifications | Test with a ROM |
| REQ-13 | `2.02 ln e^x` with a ROM v2 | `2.` | Test with a ROM |
| REQ-14 | All earlier tests of the HP-35 | They pass unchanged | Automated test |
| INV-1 | The files of the story | No ROM, no part of a listing, no emulator code | Review |

Verify: With a ROM v2, 17 ENTER 1.05 x^y shows 2.292018319; without the file it shows 2.292018318.

## References

- parent — _bmad-output/epic-hp35-emulator/epic-hp35-emulator.md, sections Requirements and Notes
- processor — _bmad-output/epic-hp35-emulator/hp35-processor.md
- behaviour — _bmad-output/epic-hp35-simulator/hp35-behaviour.md

## Notes

- Decision: 2026-12-23, Keys pressed while the program calculates wait in their order. The original would lose them, because a click on a screen is shorter than a press on a real key.
- Decision: 2026-12-23, The user supplies only ROM v2, because the virus scanner blocks the download of v4. The emulator of the sources with `?v=2` shows all 11 values of the column Manual (observed on 2026-12-23), so v2 proves REQ-12 and REQ-13.
