---
id: 1
type: story
title: "Users calculate on a Casio CFX-400"
parent: epic-casio-cfx400
covers: [REQ-01, REQ-02, REQ-03, REQ-04, REQ-05]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-casio-cfx400/cfx400-behaviour.md]
after: []
refined: true
hitl: false
risk: medium
---

# Users calculate on a Casio CFX-400

## Description

The desktop app offers the CFX-400 as a plugin in a plain drawing. Its scientific calculator works with F1 and F2, brackets, memory, constants, and the functions of the manual. The other modes, the time, and the look true to scale come in later stories.

## Requirements

- **REQ-01 — Model:** The desktop app shall offer the CFX-400 as the plugin `casio-cfx-400` with the name `Casio CFX-400`.
- **REQ-01 — Start:** WHEN the user opens the CFX-400, the plugin shall show the scientific calculator with `0.` and the angle unit `DEG`.
- **REQ-01 — Drawing:** The plugin shall show a plain drawing with the display, the four buttons B, C, L, A, and the 16 keys with all labels.
- **REQ-02 — Calculation:** WHEN the user presses keys, the CFX-400 shall calculate as the section Calculator of cfx400-behaviour.md describes.
- **REQ-02 — Priority:** The CFX-400 shall calculate × and ÷ before + and −, and brackets first.
- **REQ-02 — Constant:** WHEN the user presses an operation key twice, the CFX-400 shall keep a constant and light `K`.
- **REQ-02 — Memory:** WHEN the user presses Min, M+, M−, or MR, the CFX-400 shall store, add, subtract, or recall the memory.
- **REQ-02 — Memory sign:** WHILE the memory is not 0, the CFX-400 shall show `M`.
- **REQ-02 — Angle unit:** WHEN the user presses DEG, RAD, or GRA, the CFX-400 shall use that unit and show it.
- **REQ-02 — Entry clear:** WHEN the user presses B, the CFX-400 shall clear the entry.
- **REQ-02 — All clear:** WHEN the user presses C, the CFX-400 shall clear all but the memory.
- **REQ-02 — Only the calculator:** WHILE the modes of story 3 are missing, C with a cleared display shall do nothing.
- **REQ-03 — Key functions:** WHEN the user presses L or A, the CFX-400 shall switch the keys to F1 or F2 as the behaviour document describes.
- **REQ-03 — Indicator:** The CFX-400 shall light the quarter of the key indicator for the home position, F1, or F2.
- **REQ-03 — Back home:** WHEN a function key has acted, the CFX-400 shall return the keys to the home position.
- **REQ-04 — Display:** The CFX-400 shall show a sign and at most 8 digits of mantissa, cut from 12 inner digits.
- **REQ-04 — Exponent:** WHEN a result lies outside the normal range, the CFX-400 shall show it with an exponent of 2 digits and its sign.
- **REQ-04 — Sexagesimal:** WHEN the user presses °′″ ←, the CFX-400 shall show degrees, minutes, and seconds separated by small marks.
- **REQ-05 — Error:** IF an argument lies outside the ranges of the function table, THEN the CFX-400 shall show `E` and `0.`.
- **REQ-05 — Overflow:** IF a result exceeds ±9.9999999 × 10⁹⁹ or a divisor is zero, THEN the CFX-400 shall show `E` and `0.`.
- **REQ-05 — Brackets:** IF the user opens a 5th bracket at once or a 13th pair in one calculation, THEN the CFX-400 shall show `E` and `0.`.
- **REQ-05 — Error held:** WHILE `E` is shown, the CFX-400 shall ignore every key but C.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: the other models and the app.
- Not in this story: the base-n mode, the time and the other modes, `C1`, the return to the time, the kept state, sound, light, the look true to scale, the computer keyboard, the documents, and the package. The mouse presses all keys and buttons.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-02 | Examples 1 to 8 of the section Calculator, as printed | The printed results, example 6 in DEG as 27°17′17 | Automated test, source manual |
| REQ-02 | Examples 9 and 10 (percent) | The results of the own choice for % | Automated test, source own choice |
| REQ-02 | Constants with + − ÷ | The second number is the constant; `K` goes out with another operation key or C | Automated test, source own choice |
| REQ-02 | 5 Min, C, MR; then 0 Min | 5. with `M`; then `M` goes out | Automated test, source own choice |
| REQ-02 | 30 sin in DEG, RAD, GRA | Three different values, unit shown | Automated test |
| REQ-02 | C with `0.` shown | `0.`, nothing else changes | Automated test, source own choice |
| REQ-03 | L, A, L L, A A, L A, A L | The indicator as the section Key functions F1 and F2 says | Automated test, source manual |
| REQ-04 | 123456789; 1 ÷ 3 =; 2 ÷ 3 = | 12345678. ; 0.3333333 ; 0.6666666 | Automated test, source own choice |
| REQ-04 | 99999999 + 1 =; 1 ÷ 1000 = | Mantissa with exponent `08` ; mantissa with exponent `-03` | Automated test, source manual |
| REQ-05 | 70 x!; 2 sin⁻¹; 0 log; 1 ÷ 0 = | `E` and `0.` each time | Automated test, source manual and own choice |
| REQ-05 | 10 EXP 99 × 10 = | `E` and `0.` | Automated test, source manual |
| REQ-05 | 5 open brackets; 13 pairs | `E` and `0.` at the 5th and at the 13th | Automated test, source own choice |
| REQ-05 | `E` shown; each key and button; then C | Nothing changes; C shows `0.` and keeps the memory | Automated test, source own choice |
| REQ-01 | The app's model list | `Casio CFX-400` opens with `0.` and `DEG` | Plugin test and once in the app |
| INV-3 | The engine | No user interface, clock, sound, or static state | Review |
| INV-1, INV-4 | The files of the story; the app | No scan, picture, or logo; no code of the CFX-400 in the app | Review |

Verify: In the app, the examples of the manual pressed by mouse show their printed results.

## References

- parent — _bmad-output/epic-casio-cfx400/epic-casio-cfx400.md, section Requirements
- behaviour — _bmad-output/epic-casio-cfx400/cfx400-behaviour.md, sections Buttons and keys, Calculator, Own choices
- manual — Casio, Module No. 463 User's Guide, pp. 7 to 10, 16, 17: <https://raredigitalwatches.com/manuals/cfx_40.pdf>
- pattern — _bmad-output/epic-casio-mg880/tickets/story-users-calculate-on-an-mg-880.md

## Notes

- Risk: medium, because the manual prints no display and leaves the inner digits, the error, and the brackets open.
- Check beyond the criteria: the reviewer recomputes each printed result of examples 1 to 8 with 12 digits, cut to 8.
- Decision: 2026-12-28, 12 inner digits, 8 shown and cut, not rounded; example 7 of the manual hints at it. The user approved it.
- Decision: 2026-12-28, An error shows `E` at the left and `0.` at the right; only C ends it and keeps the memory. The user approved it.
- Decision: 2026-12-28, At most 4 brackets open at once and 12 pairs in one calculation. The user approved it.
- Decision: 2026-12-28, °′″ ← shows degrees, minutes, and seconds with small marks, seconds cut to whole ones. The user approved it.
- Decision: 2026-12-28, The other own choices of the section Own choices, Calculator, apply: constants for + − ÷, percent, memory, normal range, entry, and F1 and F2. The user approved them.
- Example 8 follows manual B (√2 + √3 × √5); manual A prints + for ×, which does not fit the value.
- The plugin keeps the four buttons in the drawing, so that story 3 adds only the modes.
