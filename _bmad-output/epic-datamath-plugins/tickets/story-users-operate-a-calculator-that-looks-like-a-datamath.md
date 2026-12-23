---
id: 3
type: story
title: "Users operate a calculator that looks like a Datamath"
parent: epic-datamath-plugins
covers: [REQ-04, REQ-09, REQ-18, REQ-19, REQ-20, REQ-21, REQ-22]
invariants: [INV-1, INV-2, INV-4]
context: [_bmad-output/epic-datamath-plugins/datamath-behaviour.md]
after: [2]
refined: true
hitl: true
risk: low
---

# Users operate a calculator that looks like a Datamath

## Description

The Datamath is drawn true to scale as vector graphics, with its switch, red display, and the computer keyboard. A person compares the look and works through the manual at the end.

## Requirements

- **REQ-04 — Switch by menu:** WHEN the user chooses a model in the context menu, the app shall show it, switched on, in place of another current one.
- **REQ-09 — Package:** The package script shall create a zip file that runs on Windows without an installed .NET and contains the app and all plugins.
- **REQ-18 — Power switch:** WHILE its switch is OFF, the Datamath shall show a dark display and ignore all keys.
- **REQ-22 — Power on:** WHEN the user moves its switch to ON, the Datamath shall start with `0.` and without earlier numbers.
- **REQ-19 — Keyboard:** WHEN the user presses a key of the section Computer keyboard, the app shall press the matching key of the Datamath.
- **REQ-20 — Look:** The app shall show the Datamath as a vector drawing true to scale, measured from reference photos, without the logo of the manufacturer.
- **REQ-21 — Only the calculator:** Each model shall appear and be moved, scaled, minimized, and closed as REQ-19 and REQ-20 of epic-hp35-simulator demand.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-4` (Neutral app)
- Must not change: The Datamath engine, the app, and the HP-35 plugin.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-04 | Change from the HP-35 to the Datamath and back | Each appears with its own outline, switched on, `0.` | Automated test |
| REQ-09 | Unpacked zip file, no installed .NET used | Both models start with `--model HP-35` and `--model TI-Datamath` | Package script; start of the package |
| REQ-18, REQ-22 | `5`, OFF, a key by click and by keyboard, ON | Dark; still dark; `0.` | Automated test |
| REQ-19 | Each key of the section Computer keyboard | The same display as a click on the calculator key | Automated test |
| REQ-20 | The Datamath beside the reference photo | Same proportions, key arrangement, and colours; "Calcseum" and "II" on the plate, no logo | Automated test of the arrangement; a person compares the look |
| REQ-20 | Digits, minus, point, overflow sign, and E | Each has its red segments at the right place | Automated test |
| REQ-21 | Click beside the outline, drag, scale, minimize, close | As with the HP-35 | Automated test; check of the real window |
| INV-2 | The tests of switch and keyboard | Each names its source or the section with our own choice | Review |
| INV-4 | The project of the app | It is unchanged by the Datamath | Review |
| INV-1 | The files of the story | No photo and no logo | Review |

Verify: In the package, the Datamath lies on the desktop without a window, looks like the photo of the original, and takes the example of manual page 7 from the computer keyboard.

## References

- parent — _bmad-output/epic-datamath-plugins/epic-datamath-plugins.md, section Requirements
- behaviour — _bmad-output/epic-datamath-plugins/datamath-behaviour.md, sections Keys and Computer keyboard
- pattern for the measurements — _bmad-output/epic-hp35-simulator/hp35-look.md
- manual — http://www.datamath.net/Manuals/TI-2500-II_US.pdf
- photo — https://commons.wikimedia.org/wiki/File:Vintage_Texas_Instruments_Pocket_LED_Calculator,_Datamath_II,_Model_TI-2500-II,_Made_in_the_USA,_Circa_1974_(9264361016).jpg (Joe Haupt, CC BY-SA 2.0)

## Notes

- The build starts with the measurements: they go into datamath-look.md beside the epic, with the source of each photo, before anything is drawn.
- Size of the original: 139 × 76 × 42 mm. No close-up of the switch was found, so its shape is our own choice.
- A person does the comparison of the look and works through manual pages 7 to 18 at the end.
