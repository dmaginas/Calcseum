---
type: epic
status: done
title: "Users calculate on an HP-35 as in 1972"
okrs: []
invariants: ["INV-1", "INV-2", "INV-3"]
sources: ["_bmad-output/forge-calculator-models/forge-calculator-models.md"]
companions: ["_bmad-output/epic-hp35-simulator/hp35-behaviour.md"]
after: []
refined: true
risk: medium
---

# Users calculate on an HP-35 as in 1972

## Description

Calcseum version 1: a desktop app in C#/.NET 10 with Avalonia that shows one calculator, the HP-35 from 1972. It is operated like the original and calculates with modern mathematics.

## Outcome

The user works through the examples of the original manual on the simulated HP-35 and gets the same displays, except for the documented last digits.

## Invariants

- **INV-1 — No foreign material:** The repository shall contain no ROM, no scan of the manual, and no code of an emulator.
- **INV-2 — Sourced tests:** Each test case for HP-35 behaviour shall name a manual page or the ROM v4 emulator as its source.
- **INV-3 — Engine without UI:** The HP-35 engine shall run without a user interface and without global state.

## Requirements

<!-- The details of each line are in hp35-behaviour.md. -->

- **REQ-01 — Number entry:** WHEN the user presses digit, decimal point, CHS, or EEX keys, the HP-35 shall build the number as the section Entry describes.
- **REQ-02 — Stack:** WHEN the user presses ENTER, R↓, x⇄y, or an operation, the HP-35 shall move the stack as the section Stack describes.
- **REQ-03 — Arithmetic:** WHEN the user presses +, −, ×, or ÷, the HP-35 shall show the exact result rounded to 10 significant digits.
- **REQ-04 — Display format:** The HP-35 shall format each number as the section Display describes.
- **REQ-05 — Clearing:** WHEN the user presses CLx or CLR, the HP-35 shall clear the same registers as the ROM v4 emulator.
- **REQ-06 — Functions:** WHEN the user presses a function key other than arc, the HP-35 shall show the exact result rounded to 10 significant digits.
- **REQ-07 — Memory:** WHEN the user presses RCL, the HP-35 shall show the number that STO saved last.
- **REQ-08 — Improper operation:** IF an operation is improper, THEN the HP-35 shall show a blinking zero until the user presses the next key.
- **REQ-09 — Overflow:** IF the magnitude of a result or entry reaches 10^100, THEN the HP-35 shall show the magnitude `9.999999999   99`.
- **REQ-10 — Underflow:** IF the magnitude of a result or entry is below 10^-99, THEN the HP-35 shall show zero.
- **REQ-11 — Silent manual:** WHERE the manual is silent, the HP-35 shall behave like the ROM v4 emulator, except for the last digits of results.
- **REQ-12 — Key layout:** The app shall show the switch and the 35 keys in the arrangement of the section Keys.
- **REQ-13 — Power switch:** WHEN the user moves the switch to ON, the HP-35 shall start with the power-on display and an empty stack and memory.
- **REQ-14 — Power off:** WHILE the switch is OFF, the HP-35 shall show a dark display and ignore all keys.
- **REQ-15 — Keyboard:** WHEN the user presses a key of the section Computer keyboard, the app shall press the matching calculator key.
- **REQ-16 — Package:** WHEN the user starts the packaged app on Windows without an installed .NET, the app shall open the HP-35.
- **REQ-17 — π:** WHEN the user presses π, the HP-35 shall show 3.141592654.
- **REQ-18 — Look:** The app shall show the HP-35 as a vector drawing true to scale, with the proportions, colours, key shapes, and seven-segment display measured from reference photos, and with the name "Calcseum" in place of the HP logo.
- **REQ-19 — Only the calculator:** The app shall show only the calculator on the desktop, without a title bar, frame, or background, and pass clicks beside its outline to the program behind it.
- **REQ-20 — Window operation:** WHEN the user drags the case, turns the mouse wheel with Ctrl, or chooses Reset size, Minimize, or Close in the context menu, the app shall move, scale in proportion, reset, minimize, or close the calculator.

## Story Coverage Matrix

| Story | Chunky Vertical Slice | Requirements Covered | Binding Invariants | OKRs Moved |
| --- | --- | --- | --- | --- |
| **S1** | Basic arithmetic with stack, entry, and display in a first window | REQ-01, REQ-02, REQ-03, REQ-04, REQ-05, REQ-08, REQ-09, REQ-10, REQ-11 | INV-1, INV-2, INV-3 | none |
| **S2** | Functions, memory, and errors | REQ-02, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-17 | INV-1, INV-2, INV-3 | none |
| **S3** | Look, switch, computer keyboard, and package | REQ-12, REQ-13, REQ-14, REQ-15, REQ-16, REQ-18, REQ-19, REQ-20 | INV-1, INV-2, INV-3 | none |

## Done when

- Every example in hp35-behaviour.md passes as an automated test with its source; the known deviations are tested with the Calcseum value.
- Every "Silent" item in hp35-behaviour.md is replaced by behaviour observed in the ROM v4 emulator.
- The user works through manual pages 1 to 19 in the packaged app on Windows and finds no difference beyond the known deviations and the print simplifications.

## Boundaries

- Non-goal: a second model, switching between models, plugins, a protocol, or worker processes.
- Non-goal: the web version in TypeScript.
- Non-goal: digits true to the original algorithms, and the bugs of ROM v2.
- Non-goal: the battery indicator and the speed of the original.
- Non-goal: publishing on emaginasion.com or making the repository public.

## References

- idea — _bmad-output/forge-calculator-models/forge-calculator-models.md, section Locked
- behaviour — _bmad-output/epic-hp35-simulator/hp35-behaviour.md
- manual — https://literature.hpcalc.org/items/735
- emulator — https://ashleyf.github.io/HP35/?v=4

## Notes

- Decision: 2026-12-23, C#/.NET 10 with Avalonia first, TypeScript web version later; ROM v4 is the reference; modern mathematics stays.
- Decision: 2026-12-23, Each story observes the "Silent" items of the keys it builds: story 1 entry, stack, and display; story 2 functions and errors; story 3 none.
- Decision: 2026-12-23, The look is as close to the original as possible, drawn as vector graphics in Avalonia and not as a bitmap. Reference photos serve only for measuring and never enter the repository. "Calcseum" stands in place of the HP logo, and the key labels use a similar free font, because the legal check is still open.
- Decision: 2026-12-23, Only the calculator is visible, without a window around it. Dragging the case moves it, Ctrl with the mouse wheel changes its size, and the context menu has Reset size, Minimize, and Close. The switch does not close the app.
- Decision: 2026-12-23, The app is tested and packaged for Windows only; Linux and macOS follow later.
- Decision: 2026-12-23, The computer keyboard also operates the calculator.
- Decision: 2026-12-23, The user interface text is English.
- Decision: 2026-12-23, The package is a zip file with one executable, without an installer.
- Decision: 2026-12-23, A result exactly between two 10-digit numbers is rounded away from zero.
- Decision: 2026-12-23, The engine receives single key presses. Key down, key up, and time follow with the first emulator.
- Decision: 2027-01-01, The epic is marked as closed; all of its stories are done.
