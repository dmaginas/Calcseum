---
id: 3
type: story
title: "Users operate a calculator that looks like an HP-35"
parent: epic-hp35-simulator
covers: [REQ-12, REQ-13, REQ-14, REQ-15, REQ-16, REQ-18, REQ-19, REQ-20]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-hp35-simulator/hp35-behaviour.md]
after: [2]
refined: true
hitl: true
risk: low
---

# Users operate a calculator that looks like an HP-35

## Description

The window becomes an HP-35 drawn true to scale as vector graphics, with switch and red display that also reacts to the computer keyboard, and it starts from a package without installed .NET. A person compares the look and works through the manual at the end.

## Requirements

- **REQ-12 — Key layout:** The app shall show the switch and the 35 keys in the arrangement of the section Keys.
- **REQ-13 — Power switch:** WHEN the user moves the switch to ON, the HP-35 shall start with the power-on display and an empty stack and memory.
- **REQ-14 — Power off:** WHILE the switch is OFF, the HP-35 shall show a dark display and ignore all keys.
- **REQ-15 — Keyboard:** WHEN the user presses a key of the section Computer keyboard, the app shall press the matching calculator key.
- **REQ-16 — Package:** WHEN the user starts the packaged app on Windows without an installed .NET, the app shall open the HP-35.
- **REQ-18 — Look:** The app shall show the HP-35 as a vector drawing true to scale, with the proportions, colours, key shapes, and seven-segment display measured from reference photos, and with the name "Calcseum" in place of the HP logo.
- **REQ-19 — Only the calculator:** The app shall show only the calculator on the desktop, without a title bar, frame, or background, and pass clicks beside its outline to the program behind it.
- **REQ-20 — Window operation:** WHEN the user drags the case, turns the mouse wheel with Ctrl, or chooses Reset size, Minimize, or Close in the context menu, the app shall move, scale in proportion, reset, minimize, or close the calculator.

## Invariants & Boundaries

- Binding invariants: `INV-1` (no foreign material), `INV-2` (sourced tests), `INV-3` (engine without UI)
- Must not change: the behaviour of the engine from stories 1 and 2.
- Must not contain: the HP logo, photos or bitmaps of the original, or its fonts without a license. Reference photos stay outside the repository.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-12 | The window at its start size and enlarged | The switch and 35 keys in the rows of the section Keys, all labels readable | Person compares with the table |
| REQ-13 | `5 STO`, switch OFF, switch ON, then RCL | The power-on display, then `0.`; compare RCL with E | Automated test |
| REQ-14 | Switch OFF, then press 5 | A dark display without reaction | Automated test |
| REQ-15 | Each key of the section Computer keyboard | The same result as a click on the calculator key | Automated test |
| REQ-15 | A key without assignment, for example Q | The display does not change | Automated test |
| REQ-16 | Unpack the zip file on Windows without installed .NET, start the app | The HP-35 opens | Person, or Windows Sandbox |
| REQ-18 | The window beside a reference photo of the original, at its start size and enlarged | The same proportions, colours, key shapes, and display digits, sharp at both sizes; "Calcseum" in place of the logo | Person compares with the photo |
| REQ-19 | The app over another program | Only the calculator is visible; a click beside its outline reaches the program behind it | Person |
| REQ-20 | Drag the case; Ctrl with the mouse wheel; each entry of the context menu | It moves, scales in proportion, returns to the start size, minimizes, and closes | Automated test for the size; person for the rest |
| Done when | Manual p. 1 to 19 in the packaged app | No difference beyond the known deviations and print simplifications | Person |

Verify: On Windows without installed .NET, the packaged app starts, shows the keys in the listed arrangement, switches on and off, and takes the example of manual page 4 from the computer keyboard.

## References

- parent — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md
- behaviour — _bmad-output/epic-hp35-simulator/hp35-behaviour.md

## Notes

- Decision: 2026-12-23, a person does the comparison of the look and the final pass through the manual.
- Decision: 2026-12-23, The look is as close to the original as possible, drawn as vector graphics in Avalonia and not as a bitmap. Reference photos serve only for measuring and never enter the repository. "Calcseum" stands in place of the HP logo, and the key labels use a similar free font, because the legal check is still open.
- Decision: 2026-12-23, Only the calculator is visible, without a window around it. Dragging the case moves it, Ctrl with the mouse wheel changes its size, and the context menu has Reset size, Minimize, and Close. The switch does not close the app.
