---
id: 5
type: story
title: "Users operate a calculator that looks like an EL-531TH"
parent: epic-sharp-el531th
covers: [REQ-24, REQ-25, REQ-26, REQ-27]
invariants: [INV-1, INV-2, INV-4]
context: [_bmad-output/epic-sharp-el531th/el531th-behaviour.md]
after: [4]
refined: true
hitl: true
risk: low
---

# Users operate a calculator that looks like an EL-531TH

## Description

The EL-531TH is drawn true to scale with its display, all keys, and their second labels, and takes the computer keyboard. A person compares the look and calculates at the end.

## Requirements

- **REQ-24 — Computer keyboard:** WHEN the user presses a matching computer key, the app shall press the key of the EL-531TH.
- **REQ-25 — Look:** The app shall show the EL-531TH as a vector drawing true to scale, without the logo of the manufacturer.
- **REQ-26 — Only the calculator:** The EL-531TH shall appear and be moved, scaled, minimized, and closed as REQ-19 and REQ-20 of epic-hp35-simulator demand.
- **REQ-27 — Package:** The package script shall include the EL-531TH in the zip file.
- **Correction of story 2 — Sign for arc hyp:** WHILE arc hyp waits for sin, cos, or tan, the EL-531TH shall light 2ndF and HYP.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-4` (Neutral app)
- Must not change: the engine of the EL-531TH, except for the sign for arc hyp; the app and the other three models.
- Not in this story: the other four colours, the hard case, the back.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-24 | Each computer key of the section Computer keyboard, digits and operations also on the number pad | The same display as a click on the calculator key | Automated test |
| REQ-24 | E after 1.5; E after ALPHA, STO, and RCL; E in HEX | Exp; the memory E; the digit E | Automated test |
| REQ-24 | ( hyp cos 1.5 + hyp sin 1.5 ) x² = (manual [4]), only from the computer keyboard | `20.08553692` | Automated test |
| REQ-24 | A key held down | It counts once | Automated test |
| REQ-24 | Another computer key, or a matching one with Ctrl or Alt | Nothing changes | Automated test |
| REQ-25 | Case, display, 48 keys, and RESET | Their places, sizes, and colours follow the measurements | Automated test |
| REQ-25 | A click on each of the 48 keys and on RESET | The key does what it did before | Automated test |
| REQ-25 | Labels of the front | "Calcseum" in place of the logo, EL-531TH on the right below the display, nothing in place of "ADVANCED D.A.L.", all other labels as on the photos | Automated test; review |
| REQ-25 | Each sign of the display | Its place follows the drawing in the manual | Automated test |
| REQ-25 | Digits of the lower line | Slanted segments; the 7 has four segments | Automated test |
| REQ-25 | The EL-531TH beside the white photo | Same proportions, arrangement, and colours | A person compares the look |
| REQ-26 | Click beside the outline, drag, scale, minimize, close | As with the HP-35 | Automated test; check of the real window |
| REQ-26 | Change from the HP-35 to the EL-531TH and back | Each appears with its own outline | Automated test |
| REQ-27 | The unpacked zip file, without an installed .NET | It contains `plugins/sharp-el-531th`, and `--model "Sharp EL-531TH"` starts the model | Package script; start of the package |
| Sign for arc hyp | 2ndF arc hyp, then tan (manual, Display) | 2ndF and HYP are lit, then neither | Automated test |
| Sign for arc hyp | hyp, then tan (manual, Display) | Only HYP is lit, then neither | Automated test |
| INV-1 | The files of the story | No photo, no logo, no font without its licence | Review |
| INV-2 | The tests of keyboard and look | Each names its source, or "own choice" | Review |
| INV-4 | The project of the app | It is unchanged | Review |

Verify: In the package, the EL-531TH lies on the desktop without a window, looks like the photo, and calculates from the computer keyboard.

## References

- parent — _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md, section Requirements
- behaviour — _bmad-output/epic-sharp-el531th/el531th-behaviour.md, sections Keys, Display, and Computer keyboard
- pattern for the measurements — _bmad-output/epic-casio-mg880/mg880-look.md
- white photo — https://www.sharp-calculators.com/wp-content/uploads/2024/09/EL-531TH-WH.jpg (Sharp, straight front view, 373 × 750 pixels without the margin)
- drawing of the front — https://global.sharp/contents/calculator/support/guidebook/documents/OperationGuide_EL531TH.pdf, p. 3 (sharp at any size)
- drawing of the display — https://www.sharp-calculators.com/wp-content/uploads/manuals/1136-el531tg-el531th_om_en.pdf, section Display
- size — https://global.sharp/products/calculators/sc_calculator/el-531th_531tg/index.html (80 × 161 × 15 mm)

## Notes

- The build starts with the measurements. They go into el531th-look.md beside the epic, with the source of each value, before anything is drawn. The photo and the PDF files stay outside the repository.
- The photo is not distorted: its proportions, 2.011, match those of the original, 161 : 80 = 2.013. It decides sizes and colours, the drawing in the guide the shapes of the small labels.
- The present drawing has other proportions than the original. The size at the start should fit those of the other models, about 5 units for each millimetre.
- Seen in the photo: the white upper part ends in a straight line below EL-531TH, and a white edge surrounds the black field of the keys. The four arrow keys are white and stand in a cross, HOME and 2ndF to the left, ON/C and MODE to the right.
- Seen in the photo: ON/C is pink; 2ndF has an orange ring and ALPHA a green one; RCL, STO, and M+ have green labels.
- Seen in the photo: labels for 2ndF are orange, those for ALPHA green. White are STAT VAR, NOT, AND, OR, XOR, XNOR, (x,y), DATA, RESET, NEG, and ENT; CD is orange. ▶HEX, ▶BIN, ▶PEN, ▶OCT, and ▶DEC are black on an orange field. The present drawing shows some of them in other colours.
- Seen in the drawings of the display: 2ndF, HYP, ALPHA, FIX, SCI, ENG, DEG, RAD, GRAD, STAT, and M stand in one line from left to right, ← and → at the two ends of the equation, ▲ and ▼ at its left end. This replaces the places that story 4 chose.
- The drawings show no signs for the number bases. They keep their present place as an own choice.
- The README drops "not finished" and lists all computer keys.
- Decision: 2026-12-23, The EL-531TH is drawn in white, one of its five colours.
- Decision: 2026-12-23, "Calcseum" replaces the logo, as on the other models. "ADVANCED D.A.L." is left out, because it looks like a trademark and the legal check is still open.
- Decision: 2026-12-23, RESET stands on the front, below MODE. The photo and the guide show it there; only the manual, which also covers the EL-531TG, puts it on the back.
- Decision: 2026-12-23, The computer key E presses Exp, but log, the key with the letter E, in HEX and while ALPHA is lit.
- Decision: 2026-12-23, The missing sign 2ndF for arc hyp is corrected in this story, although it belongs to the engine.
- Decision: 2026-12-23, The computer keys in the section Computer keyboard of el531th-behaviour.md apply. They are our own choice; the user approved them.
