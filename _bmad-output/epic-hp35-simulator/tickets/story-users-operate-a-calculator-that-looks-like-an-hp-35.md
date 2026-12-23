---
id: 3
type: story
title: "Users operate a calculator that looks like an HP-35"
parent: epic-hp35-simulator
covers: [REQ-12, REQ-13, REQ-14, REQ-15, REQ-16]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-hp35-simulator/hp35-behaviour.md]
after: [2]
refined: true
hitl: true
risk: low
---

# Users operate a calculator that looks like an HP-35

## Description

The window becomes a drawn HP-35 with switch and red display that also reacts to the computer keyboard, and it starts from a package without installed .NET. A person compares the look and works through the manual at the end.

## Requirements

- **REQ-12 — Key layout:** The app shall show the switch and the 35 keys in the arrangement of the section Keys.
- **REQ-13 — Power switch:** WHEN the user moves the switch to ON, the HP-35 shall start with the power-on display and an empty stack and memory.
- **REQ-14 — Power off:** WHILE the switch is OFF, the HP-35 shall show a dark display and ignore all keys.
- **REQ-15 — Keyboard:** WHEN the user presses a key of the section Computer keyboard, the app shall press the matching calculator key.
- **REQ-16 — Package:** WHEN the user starts the packaged app on Windows without an installed .NET, the app shall open the HP-35.

## Invariants & Boundaries

- Binding invariants: `INV-1` (no foreign material), `INV-2` (sourced tests), `INV-3` (engine without UI)
- Must not change: the behaviour of the engine from stories 1 and 2.
- Must not contain: the HP logo, photos of the original, or its fonts without a license.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-12 | The window at its start size and enlarged | The switch and 35 keys in the rows of the section Keys, all labels readable | Person compares with the table |
| REQ-13 | `5 STO`, switch OFF, switch ON, then RCL | The power-on display, then `0.`; compare RCL with E | Automated test |
| REQ-14 | Switch OFF, then press 5 | A dark display without reaction | Automated test |
| REQ-15 | Each key of the section Computer keyboard | The same result as a click on the calculator key | Automated test |
| REQ-15 | A key without assignment, for example Q | The display does not change | Automated test |
| REQ-16 | Unpack the zip file on Windows without installed .NET, start the app | The HP-35 opens | Person, or Windows Sandbox |
| Done when | Manual p. 1 to 19 in the packaged app | No difference beyond the known deviations and print simplifications | Person |

Verify: On Windows without installed .NET, the packaged app starts, shows the keys in the listed arrangement, switches on and off, and takes the example of manual page 4 from the computer keyboard.

## References

- parent — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md
- behaviour — _bmad-output/epic-hp35-simulator/hp35-behaviour.md

## Notes

- Decision: 2026-12-23, a person does the comparison of the look and the final pass through the manual.
