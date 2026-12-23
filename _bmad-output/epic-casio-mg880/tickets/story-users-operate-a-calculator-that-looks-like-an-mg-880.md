---
id: 4
type: story
title: "Users operate a calculator that looks like an MG-880"
parent: epic-casio-mg880
covers: [REQ-20, REQ-21, REQ-22, REQ-23]
invariants: [INV-1, INV-2, INV-4]
context: [_bmad-output/epic-casio-mg880/mg880-behaviour.md]
after: [2, 3]
refined: true
hitl: true
risk: low
---

# Users operate a calculator that looks like an MG-880

## Description

The MG-880 is drawn true to scale with LCD, switch, and all 23 keys, and takes the computer keyboard. A person compares the look and plays a round at the end.

## Requirements

- **REQ-20 — Computer keyboard:** WHEN the user presses a matching computer key, the app shall press the key of the MG-880.
- **REQ-21 — Look:** The app shall show the MG-880 as a vector drawing true to scale, measured from photos, without the logo of the manufacturer.
- **REQ-22 — Only the calculator:** The MG-880 shall appear and be moved, scaled, minimized, and closed as REQ-19 and REQ-20 of epic-hp35-simulator demand.
- **REQ-23 — Package:** The package script shall include the MG-880 in the zip file.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-4` (Neutral app)
- Must not change: the engine of the MG-880, its sound, the app, the HP-35, and the Datamath.
- Not in this story: the switch on the computer keyboard; it needs the mouse, as on the other models.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-20 | Each computer key of the section Computer keyboard, also on the number pad | The same display as a click on the calculator key | Automated test |
| REQ-20 | The computer key for GAME, then those for AIM and FIRE | A game starts and can be played without the mouse | Automated test |
| REQ-20 | Each digit in the melody mode, held and released | Its note, until the key goes up | Automated test |
| REQ-20 | The computer key for MELODY in the melody mode, twice | The song starts, then stops | Automated test |
| REQ-20 | Another computer key, or a matching one with Ctrl or Alt | Nothing changes | Automated test |
| REQ-21 | Case, display, switch, and keys | Their places, sizes, and colours follow the measurements | Automated test |
| REQ-21 | Each character, the point, `GAME OVER`, M, and K | Slanted segments as in the photos; the 7 has four segments | Automated test |
| REQ-21 | A click on each of the three ovals, and on each position of the slider | The slider and the mode change to this position | Automated test |
| REQ-21 | Labels of the front | "Calcseum" in place of the logo, and the other labels as decided in the Notes | Automated test; review |
| REQ-21 | The MG-880 beside the photos | Same proportions, arrangement, and colours | A person compares the look |
| REQ-22 | Click beside the outline, drag, scale, minimize, close | As with the HP-35 | Automated test; check of the real window |
| REQ-22 | Change from the HP-35 to the MG-880 and back | Each appears with its own outline | Automated test |
| REQ-23 | The unpacked zip file, without an installed .NET | It contains `plugins/casio-mg-880`, and `--model "Casio MG-880"` starts the model | Package script; start of the package |
| INV-1 | The files of the story | No photo and no logo | Review |
| INV-2 | The tests of keyboard and look | Each names its source, or "own choice" | Review |
| INV-4 | The project of the app | It is unchanged | Review |

Verify: In the package, the MG-880 lies on the desktop without a window, looks like the photo, and can be played from the computer keyboard.

## References

- parent — _bmad-output/epic-casio-mg880/epic-casio-mg880.md, section Requirements
- behaviour — _bmad-output/epic-casio-mg880/mg880-behaviour.md, sections Keys and switch, Computer keyboard, and Game
- pattern for the measurements — _bmad-output/epic-datamath-plugins/datamath-look.md
- photo 1 — https://img1.kakaku.k-img.com/images/maga/11983/img002.jpg (front, display `0.`; from the article in mg880-behaviour.md)
- photo 2 — http://weltenschule.de/TableHooters/picts/Casio_MG-880.jpeg (front, display `12345678.`; from the collector page)
- photo 3 — https://img1.kakaku.k-img.com/images/maga/11983/img005.jpg (upper half at an angle, switch)

## Notes

- The build starts with the measurements. They go into mg880-look.md beside the epic, with the source of each value, before anything is drawn. The photos stay outside the repository.
- Size of the original: 114 × 68 mm (catalogue). The photos show the front slightly distorted, so the key grid is evened out, as for the Datamath.
- Seen in the photos: the digits of the LCD are slanted, and the 7 also has the upper left segment. The present drawing shows them upright, and the 7 with three segments.
- Seen in the photos: the switch is one short slider in a black slot. Above it are three ovals, brown OFF, orange with a melody sign, and blue CAL, joined to its positions by lines.
- Seen in the photos: the blue key has a small square as its label, with MELODY above and GAME below. Note names stand above the keys, ON, AIM, and FIRE below. Thin blue frames surround the blue key, AIM, and FIRE.
- Photo 2 shows free space to the left of the 8 digits. The places of `GAME OVER`, M, and K are not in the photos; the build takes `GAME OVER` from videos B and C. M and K are own choices if no source shows them.
- If the labels need a font, its licence goes into the package.
- The README drops "in progress" and "drawn plainly" and lists all computer keys.
- Decision: 2026-12-23, The computer keys in the section Computer keyboard of mg880-behaviour.md apply. They are our own choice; the user approved them.
- Decision: 2026-12-23, "Calcseum" replaces the logo. "ELECTRONIC CALCULATOR", "MG-880", "AUTO POWER-OFF", and the plain labels stay as on the original, although there is no automatic power-off. The user approved it.
- Decision: 2026-12-23, The badge with three notes and "GAME" and the melody sign on the orange oval are not copied, because the legal check is still open. A simple drawing of our own with the same place, size, and colours replaces each. The user approved it.
