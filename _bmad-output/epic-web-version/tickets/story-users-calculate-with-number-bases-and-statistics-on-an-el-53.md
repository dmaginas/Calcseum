---
id: 7
type: story
title: "Users calculate with number bases and statistics on an EL-531TH in the browser"
parent: epic-web-version
covers: [REQ-10, REQ-11, REQ-24, REQ-25, REQ-44]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6, INV-7]
context: [_bmad-output/epic-sharp-el531th/el531th-behaviour.md, _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md]
after: [6]
refined: true
hitl: false
risk: medium
---

# Users calculate with number bases and statistics on an EL-531TH in the browser

## Description

The web EL-531TH calculates in the bases 2, 5, 8, and 16 and evaluates data, so that it does everything that the desktop app does. It is the last story of the epic.

## Requirements

- **REQ-24 — Number bases:** WHILE a base of 2, 5, 8, or 16 is selected, the web EL-531TH shall behave as REQ-20 of epic-sharp-el531th demands.
- **REQ-24 — Statistics:** WHILE a statistics mode is on, the web EL-531TH shall behave as REQ-21 of epic-sharp-el531th demands.
- **REQ-24 — Data:** WHEN the user browses, corrects, or deletes data, the web EL-531TH shall behave as REQ-22 of epic-sharp-el531th demands.
- **REQ-24 — Clearing:** WHEN the user clears, changes the mode, or resets, the web EL-531TH shall treat base and data as el531th-behaviour.md describes.
- **REQ-24 — Errors:** IF a number, a data set, or a statistics value breaks a limit of el531th-behaviour.md, THEN the web EL-531TH shall show the error named there.
- **REQ-10 — E in HEX:** WHILE HEX is selected, the web EL-531TH shall press log, the key of the digit E, for the computer key E.
- **REQ-10 — Other computer keys:** WHILE a base or a statistics mode is on, each other computer key shall press the same calculator key as before.
- **REQ-11 — Shared test cases:** The tests in `calcseum-models` shall pass each case of the copies of `el-531th-bases.json` and `el-531th-statistics.json`.
- **REQ-11 — Other tests:** The TypeScript tests shall check, with the same source, each engine case in the C# test code that needs bases or statistics.
- **REQ-44 — Same cases in both repositories:** IF one of the three case files of the EL-531TH differs from Calcseum, THEN the automated check shall fail.
- **REQ-25 — Documents:** The documents of both repositories shall name number bases and statistics as part of the web EL-531TH, no longer as missing.
- **REQ-25 — Version:** WHEN the EL-531TH is shown, the label shall show the version `1.1.0`.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (Same behaviour), `INV-6` (Static site), `INV-7` (Isolated foreign code)
- Must not change: the code of Calcseum, `models.json`, `tests/cases`, `shared/calcseum.js`, the other models in `calcseum-models`, and the drawing of the EL-531TH.
- Must not change: what the web EL-531TH shows with decimal numbers in the normal mode, except that the five keys for bases and STAT now work.
- Not in this story: data or memories that stay after the page is closed, or after a change to another model.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-11, REQ-24 | The cases of `el-531th-bases.json`, among them the example [9] of the manual | The web engine shows each listed display | Automated test |
| REQ-11, REQ-24 | The cases of `el-531th-statistics.json`, among them the examples [13] and [14] of the manual | The web engine shows each listed display | Automated test |
| REQ-11, REQ-24 | The cases of `el-531th.json` and all other tests of story 6 | They still pass, except the two for "without number bases and statistics", which go | Automated test |
| REQ-11, REQ-24 | The remaining C# tests of bases, statistics, and data | The same results in TypeScript | Automated test |
| REQ-24 | 512 ▶BIN; 511 ▶BIN | `Error 2`; `111111111` with b lit | Automated test |
| REQ-24 | The regressions EXP, LOG, PWR, INV with the calculated table | The values of the table | Automated test |
| REQ-24 | SD: a data set above 100 items | `Error 3`; the data stay as they were | Automated test |
| REQ-24 | CA, MODE 0, HOME, OFF, M-CLR, RESET in a base | Decimal numbers again | Automated test |
| REQ-24 | ▶HEX in a statistics mode | Nothing changes | Automated test |
| REQ-24 | By mouse: 2ndF ▶HEX 1AC, then 2ndF ▶BIN | `1AC▶BIN` and `110101100`, with b lit | Browser test |
| REQ-24 | By mouse: MODE 1 0, 95 DATA, 80 DATA, DATA, 75 (x,y) 3 DATA, 50 DATA, RCL x̄ | `75.71428571`, with STAT lit | Browser test |
| REQ-10 | E in HEX; E in BIN; E with decimal numbers | The digit E; nothing; Exp | Automated test |
| REQ-10 | Each computer key except Tab, in HEX and in a statistics mode | The same display as a click on the calculator key | Automated test |
| REQ-44 | A copy of a case file that differs | The existing check fails | Automated test |
| REQ-25 | The READMEs of both repositories and of the model | Nothing calls bases or statistics missing | Review |
| REQ-25 | The EL-531TH in the showcase | The label shows version `1.1.0` | Browser test |

Verify: In the showcase, 2ndF ▶HEX 5A OR C3 = shows `db` with H lit, and MODE 1 1 with the data of the example [13] gives RCL r = `0.995176343`.

## References

- parent — _bmad-output/epic-web-version/epic-web-version.md, section Requirements
- desktop epic — _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md, section Requirements, REQ-20 to REQ-23
- behaviour — _bmad-output/epic-sharp-el531th/el531th-behaviour.md, sections [9], [13] to [16], Fractions, times, and number bases, Statistics, and the own choices for the stories 6 and 4
- previous story — _bmad-output/epic-web-version/tickets/story-users-calculate-with-equations-on-an-el-531th-in-the-browser.md

## Notes

- Built in the repository `calcseum-models`, as an external model; only the documents change in Calcseum.
- Risk: medium, because the engine of story 6 changes in many places, but the shared cases cover it closely.
- Check beyond the criteria: press the same long random sequences of keys on the C# engine and on the web engine once, now with bases and statistics. Both show the same displays.
- The own choices for bases and statistics were approved for the desktop app on 2026-12-23. They count here unchanged; this story decides nothing new about the behaviour.
- The drawing already has all keys, labels, and signs, also b, P, o, H, and STAT.
- Decision: 2026-12-27, The version rises from `1.0.0` to `1.1.0`, because the model gets new functions.
- Decision: 2026-12-27, Number bases and statistics stay in one story, because both change the same files of the engine; so one review and one upload are enough.
- Order of the upload: only `calcseum-models`; `models.json` stays as it is.
