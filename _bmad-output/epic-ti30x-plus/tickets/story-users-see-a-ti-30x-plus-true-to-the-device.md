---
id: 7
type: story
title: "Users see a TI-30X Plus true to the device"
parent: epic-ti30x-plus
covers: [REQ-26, REQ-27, REQ-28, REQ-29, REQ-30]
invariants: [INV-1, INV-4]
context: [_bmad-output/epic-ti30x-plus/ti30x-look.md, _bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [1]
refined: true
hitl: true
risk: medium
---

# Users see a TI-30X Plus true to the device

## Description

The plain drawing gives way to one true to scale after ti30x-look.md, and the computer keyboard presses the keys. The documents and the package carry the model. A person compares the drawing with photo F and starts the packed app.

## Requirements

- **REQ-26 — Look:** The TI-30X Plus shall appear as a vector drawing with the measures and colours of ti30x-look.md.
- **REQ-26 — Labels:** The drawing shall show the labels of all 45 keys and their second functions as ti30x-look.md lists them.
- **REQ-26 — No logo:** The drawing shall show "Calcseum" in place of the logo and the name of the manufacturer.
- **REQ-26 — Display:** The display shall show every screen of the engine in the dot grid of ti30x-look.md.
- **REQ-26 — Status line:** The display shall draw the signs of the status line as dots of the same grid.
- **REQ-26 — Arrow pad:** WHEN the user clicks a quarter of the arrow pad, the TI-30X Plus shall press the arrow key of this quarter.
- **REQ-27 — Computer keyboard:** WHEN the user presses a computer key of the table in the Notes, the TI-30X Plus shall press its key.
- **REQ-27 — Held:** WHILE the user holds a computer key, the TI-30X Plus shall show its key as pressed.
- **REQ-27 — Once:** WHILE the user holds a computer key, the TI-30X Plus shall count it once.
- **REQ-27 — Other keys:** IF the user presses another computer key, or one with Ctrl or Alt, THEN the TI-30X Plus shall change nothing.
- **REQ-28 — Only the calculator:** The TI-30X Plus shall appear and be operated as REQ-19 and REQ-20 of epic-hp35-simulator demand.
- **REQ-29 — Documents:** The README shall describe the TI-30X Plus as complete on the desktop, with its computer keyboard.
- **REQ-30 — Package:** The package script shall put the plugin `ti-30x-plus` and the licences of its fonts into the zip file.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-4` (Neutral app)
- Must not change: the engine of the TI-30X Plus and its kept state, the other models, and the app.
- Not in this story: the web model and the README of calcseum-models (8); the contrast, the solar cell, and the battery (non-goals of the epic); a new release.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-26 | Case, solar cell, display, keys, and arrow pad | Their places, sizes, and colours follow ti30x-look.md | Automated test |
| REQ-26 | Labels of the front, on the keys, and above them | All labels of ti30x-look.md inside their places; "Calcseum"; no logo and no "Texas Instruments" | Automated test; review |
| REQ-26 | `√45 + 1/2 √80` in DEG | The dots and signs at their places of ti30x-look.md, as in photo B | Automated test |
| REQ-26 | 2ND, FIX, H, B, O, SCI, ENG, DEG, RAD, GRAD, ▸, ▲, ▼, and L1 to L3 | Each sign at its place, none over another | Automated test |
| REQ-26 | The calculator is off | No dot and no sign | Automated test |
| REQ-26 | A click into each quarter of the arrow pad, and beside its round corners | The arrow key of this quarter ; nothing | Automated test |
| REQ-26 | The drawing beside photo F | Same proportions, arrangement, and colours | A person compares the look |
| REQ-27 | Each computer key of the table, also on the number pad | The same display as a click on the key | Automated test |
| REQ-27 | X held until the system repeats it | One `x`, the key drawn as pressed until it is released | Automated test |
| REQ-27 | Another key, or a matching one with Ctrl or Alt | Nothing changes | Automated test |
| REQ-28 | Click beside the outline, drag, scale, minimize, close | As with the HP-35 | Automated test; check of the real window |
| REQ-29 | The README | The keyboard table; no "plain drawing" and no "in work" for the desktop | Review |
| REQ-30 | The unpacked zip file, without an installed .NET | It contains `plugins/ti-30x-plus`, and `--model "TI-30X Plus MathPrint"` starts it | Package script; start of the package |
| INV-1 | The files of the story | No photo, no scan, no logo | Review |
| INV-4 | The project of the app | Unchanged | Review |

Verify: In the package, the TI-30X Plus lies on the desktop without a window, looks like photo F, and calculates 1/2 + 1/3 = 5/6 from the computer keyboard.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- look — _bmad-output/epic-ti30x-plus/ti30x-look.md
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Keyboard and Display
- photo F — https://education.ti.com/en-au/products/calculators/scientific-calculators/ti-30x-plus-mp.html
- window rules — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md, REQ-19 and REQ-20
- pattern — _bmad-output/epic-sharp-el531th/tickets/story-users-operate-a-calculator-that-looks-like-an-el-531th.md

## Notes

- The person's steps: compare the drawing with photo F; start the packed app and use the computer keyboard.
- Risk: medium, because the display of stories 1 to 6 moves to another dot grid and the status line gets new letters.
- Decision: 2027-01-01, The story is not split. The look and the keyboard would work on their own, but both change only the plugin and share the check by a person. The owner approved it.
- Decision: 2027-01-01, "Calcseum" replaces the logo and "Texas Instruments"; TI-30X Plus and MathPrint stay. The owner approved it.
- Decision: 2027-01-01, Signs of the status line that are not lit are invisible, although photo D2 shows them faintly. The owner approved it.
- Decision: 2027-01-01, The computer keyboard is our own choice; the build adds it to ti30x-behaviour.md. It follows the EL-531TH where both have the same key. The owner approved it.

  | Computer key | TI-30X Plus |
  |---|---|
  | 0 to 9, also on the number pad | the digit |
  | . or , | . |
  | + − * / ( ) | + − × ÷ ( ) |
  | Enter or = | enter |
  | Arrow keys | ◀ ▶ ▲ ▼ |
  | Backspace | delete |
  | Delete or Esc | clear |
  | Home | on |
  | Tab | 2nd |
  | N | (−) |
  | F | n/d |
  | Y or ^ | xⁿ |
  | Q | x² |
  | E | EE |
  | S, C, T | sin, cos, tan |
  | L | ln log |
  | W | e□ 10□ |
  | P | π e i |
  | ! | ! nCr nPr |
  | X | x with yzt and abcd |
  | R | sto→ |
  | A | ◂▸≈ |
  | M, D, B, O | math, data, table, mode |
