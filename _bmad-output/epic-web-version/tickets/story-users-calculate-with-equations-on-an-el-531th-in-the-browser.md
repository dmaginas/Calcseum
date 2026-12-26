---
id: 6
type: story
title: "Users calculate with equations on an EL-531TH in the browser"
parent: epic-web-version
covers: [REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-23, REQ-25, REQ-27, REQ-30, REQ-31, REQ-40, REQ-44]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6, INV-7]
context: [_bmad-output/epic-sharp-el531th/el531th-behaviour.md, _bmad-output/epic-sharp-el531th/el531th-look.md, _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md]
after: [9, 13]
refined: true
hitl: true
risk: high
---

# Users calculate with equations on an EL-531TH in the browser

## Description

The EL-531TH comes to the web version as an external model from `calcseum-models`. It takes whole equations with functions, memories, fractions, and times, in its complete drawing; number bases and statistics follow in story 7. A person compares the drawing with the desktop app and hits the small keys on a phone.

## Requirements

- **REQ-40 — Own folder:** The repository `calcseum-models` shall hold the EL-531TH with its engine, drawing, and tests in the folder `models/el-531th`.
- **REQ-40 — Listed:** The file `models.json` of Calcseum shall list the EL-531TH with the name `Sharp EL-531TH` and the fields of the HP-35 entry.
- **REQ-30 — Label:** WHEN the EL-531TH is shown, the label shall show `Sharp EL-531TH, 2010s`.
- **REQ-07 — Look:** The web EL-531TH shall draw itself as SVG with the measures and colours of el531th-look.md.
- **REQ-08 — Size:** The web app shall show the whole EL-531TH, scaled in proportion, in windows from 360 × 640 CSS pixels.
- **REQ-31 — Largest size:** The web app shall draw the EL-531TH at most as high as the desktop app does at its start.
- **REQ-09 — Mouse and touch:** WHEN the user presses a key or RESET by mouse or touch, the EL-531TH shall press the matching key.
- **REQ-10 — Computer keyboard:** WHEN the user presses a computer key of el531th-behaviour.md, section Computer keyboard, except Tab, the EL-531TH shall press its calculator key.
- **REQ-10 — 2ndF:** WHEN the user presses the computer key Z, the web EL-531TH shall press 2ndF.
- **REQ-10 — Tab:** WHEN the user presses Tab, the web EL-531TH shall press no key.
- **REQ-10 — Held key:** WHILE the user holds a computer key down, the EL-531TH shall count it once.
- **REQ-23 — Start:** WHEN the EL-531TH is shown, the EL-531TH shall show an empty upper line, `0.`, and DEG.
- **REQ-23 — Equations:** The web EL-531TH shall take, show, calculate, and recall equations as REQ-02 to REQ-10 of epic-sharp-el531th demand.
- **REQ-23 — Functions:** The web EL-531TH shall calculate functions, angles, and coordinates as REQ-11 to REQ-13 of epic-sharp-el531th demand.
- **REQ-23 — Memories:** The web EL-531TH shall handle memories, chains, MDF, and RANDOM as REQ-14 to REQ-17 of epic-sharp-el531th demand.
- **REQ-23 — Fractions and times:** The web EL-531TH shall handle fractions and times as REQ-18 and REQ-19 of epic-sharp-el531th demand.
- **REQ-23 — Clearing:** The web EL-531TH shall clear as REQ-23 of epic-sharp-el531th demands.
- **REQ-23 — Number bases not yet:** WHEN the user presses 2ndF and ▶BIN, ▶PEN, ▶OCT, ▶HEX, or ▶DEC, the web EL-531TH shall leave number and equation unchanged.
- **REQ-23 — Statistics not yet:** WHEN the user chooses STAT in the menu MODE, the web EL-531TH shall keep showing this menu.
- **REQ-11 — Shared test cases:** The tests in `calcseum-models` shall pass each case of a copy of `tests/cases/el-531th.json`.
- **REQ-11 — Other tests:** The TypeScript tests shall check, with the same source, each engine case in the C# test code that needs neither bases nor statistics.
- **REQ-44 — Same cases in both repositories:** IF one of the three case files of the EL-531TH is missing in `calcseum-models` or differs from Calcseum, THEN the automated check shall fail.
- **REQ-27 — Licences:** The built site of `calcseum-models` shall contain the licence of each font and library that the EL-531TH ships.
- **REQ-25 — Documents:** The documents of both repositories shall name the EL-531TH as a web model of `calcseum-models`.
- **REQ-25 — Differences named:** The README of Calcseum shall state that Z replaces Tab on the web EL-531TH, and that number bases and statistics are missing there.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (Same behaviour), `INV-6` (Static site), `INV-7` (Isolated foreign code)
- Must not change: the web app of Calcseum except `models.json` and documents, `shared/calcseum.js`, the other models in `calcseum-models`, the desktop app with its EL-531TH, and `tests/cases`.
- Not in this story: number bases, logical operations, and statistics (story 7). Their keys and labels are drawn.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-11, REQ-23 | The cases of `el-531th.json`, among them the examples [1] to [8] and [10] to [12] of the manual | The web engine shows each listed display | Automated test |
| REQ-11, REQ-23 | The table [16], both sides of each limit, without bases | A result inside, `Error 2` outside | Automated test |
| REQ-11, REQ-23 | Equations of 142 and 143 characters | A result; `Error 4` | Automated test |
| REQ-23 | The EL-531TH opens | Upper line empty, `0.`, DEG | Browser test |
| REQ-23 | `25`, then 2ndF ▶BIN | Still `25.`; no sign of a base | Automated test |
| REQ-23 | MODE 1, then ON/C, then `1+2=` | After MODE 1 still `NORMAL STAT`, and STAT is not lit; at the end `3.` | Automated test |
| REQ-09, REQ-10 | ( hyp cos 1.5 + hyp sin 1.5 ) x² = by mouse, by touch, and by the computer keyboard | `20.08553692` each time | Browser test |
| REQ-09 | A click on each of the 48 keys and on RESET | The matching key is pressed | Browser test |
| REQ-10 | Each computer key of the table except Tab | The same display as a click on the calculator key | Automated test |
| REQ-10 | E after 1.5; E while ALPHA is lit | Exp; the memory E | Automated test |
| REQ-10 | Z, then S, then `0.8` and Enter | `53.13010235` | Browser test |
| REQ-10 | T, then `45` and Enter | `1.` | Browser test |
| REQ-10 | Tab with the focus in the page | 2ndF is not lit; the focus moves | Browser test |
| REQ-10 | The arrow keys and Home of the computer keyboard, with the focus in the page and in the frame | Cursor, playback, and HOME work | Browser test |
| REQ-10 | The computer key `5` held down until it repeats | One `5` | Browser test |
| REQ-08, REQ-31 | Windows of 360 × 640 and 1920 × 1080 CSS pixels | The whole EL-531TH; at most 790 high | Browser test |
| REQ-30 | The EL-531TH in the showcase | The label `Sharp EL-531TH, 2010s` with author, version, and address | Browser test |
| REQ-07 | Case, LCD, keys, labels, and signs | Places, sizes, and colours follow el531th-look.md | Browser test |
| REQ-40 | The repository `calcseum-models` and `models.json` | The folder `models/el-531th`; an entry for the EL-531TH | Review |
| REQ-44 | The copy of one of the three case files missing | The check fails | Automated test |
| REQ-44 | One expected display changed in a copy | The check fails | Once by hand |
| REQ-27 | The built folder of `calcseum-models` | The licence of each font and library that the EL-531TH ships | Automated test |
| REQ-25 | The READMEs of both repositories | Both name the EL-531TH; that of Calcseum names Z and what is missing | Review |
| REQ-07, REQ-09 | The web EL-531TH beside the desktop app, on a computer and a phone | The drawing is true to the desktop app; the small keys can be hit | By a person |

Verify: In the showcase, 3 a b/c 1 a b/c 2 + 4 a b/c 3 = shows `4r5r6.`, and on a phone a person enters it without a wrong key.

## References

- parent — _bmad-output/epic-web-version/epic-web-version.md, section Requirements
- desktop epic — _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md, section Requirements
- behaviour — _bmad-output/epic-sharp-el531th/el531th-behaviour.md, without number bases and statistics
- look — _bmad-output/epic-sharp-el531th/el531th-look.md
- messages — https://github.com/dmaginas/calcseum-models/blob/main/docs/guide.md
- shared cases — story 13, _bmad-output/epic-web-version/tickets/story-the-tests-share-the-cases-of-the-el-531th.md

## Notes

- Built in the repository `calcseum-models`, as an external model; only `models.json` and the documents change in Calcseum.
- Risk: high, because it is the largest engine of the four, and a wrong last digit is hard to see.
- Check beyond the criteria: press the same long random sequences of keys on the C# engine and on the web engine once, without bases and statistics. Both show the same displays.
- Person: compares the drawing with the desktop app, and enters equations on a phone.
- Decision: 2026-12-26, Tab stays with the browser, so that the menu stays reachable without a mouse. Z presses 2ndF; T stays tan.
- Decision: 2026-12-26, Fractions and times stay in this story, because taking them out of the engine would cost more than it saves.
- Decision: 2026-12-26, The label shows `2010s`, the decade that the README names for this model.
- The letters of Source Sans 3 and Source Serif 4 become outlines with their licences, as on the HP-35. The site ships no font file.
- The copy has all three case files, because the check of REQ-44 demands every file of the model. The tests of this story run only `el-531th.json`.
- Memories do not stay after the page is closed, or after a change to another model, as in the desktop app.
- Order of the upload: first `calcseum-models`, then `models.json` of Calcseum. Push Calcseum first, because the CI of `calcseum-models` reads its cases.
