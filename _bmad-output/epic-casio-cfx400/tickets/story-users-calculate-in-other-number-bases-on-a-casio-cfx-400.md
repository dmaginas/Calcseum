---
id: 2
type: story
title: "Users calculate in other number bases on a Casio CFX-400"
parent: epic-casio-cfx400
covers: [REQ-06]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-casio-cfx400/cfx400-behaviour.md]
after: [1]
refined: true
hitl: false
risk: low
---

# Users calculate in other number bases on a Casio CFX-400

## Description

The CFX-400 of story 1 gets its base-n mode: it converts and calculates in BIN, OCT, DEC, and HEX with AND, OR, XOR, and NEG in the ranges of the manual. Until story 3 brings the other modes, C with a cleared display switches between the two calculator modes.

## Requirements

- **REQ-06 — Base-n:** WHEN the user presses keys in the base-n mode, the CFX-400 shall calculate as the section Base-n calculator of cfx400-behaviour.md describes.
- **REQ-06 — Enter the mode:** WHEN the user presses C with a cleared display in the scientific mode, the CFX-400 shall show `C2`, then `0.` with `DEC`.
- **REQ-06 — Leave the mode:** WHEN the user presses C with a cleared display in the base-n mode, the CFX-400 shall show `C1`, then the scientific mode with `0.`.
- **REQ-06 — Kept on the way:** WHEN the user switches between the two calculator modes, the CFX-400 shall keep the memory and the angle unit.
- **REQ-06 — Base keys:** WHEN the user presses DEC, BIN, OCT, or HEX, the CFX-400 shall show the number shown in that base and show the base.
- **REQ-06 — Base of the next entry:** WHEN the user presses a base key after an operation key, the CFX-400 shall take the next entry in that base.
- **REQ-06 — Digits:** WHILE a base is set, the CFX-400 shall ignore every digit that the base does not have.
- **REQ-06 — Hex digits:** The CFX-400 shall show the hex digits as `A b C d E F`.
- **REQ-06 — Display:** The CFX-400 shall show the number at the right with a point, and the base below it.
- **REQ-06 — Operations:** WHEN the user presses + − × ÷, the CFX-400 shall calculate with integers and cut a quotient to an integer.
- **REQ-06 — Priority:** The CFX-400 shall calculate × ÷ before + −, these before AND, and AND before OR and XOR.
- **REQ-06 — Logic:** WHEN the user presses AND, OR, or XOR between two numbers, the CFX-400 shall combine their bits.
- **REQ-06 — NEG:** WHEN the user presses NEG, the CFX-400 shall show the two's complement of the number shown.
- **REQ-06 — Constant:** WHEN the user presses + − × ÷ twice, the CFX-400 shall keep a constant and light `K`, as in the scientific mode.
- **REQ-06 — Negative numbers:** The CFX-400 shall show a negative number with a minus sign in DEC and as its two's complement in BIN, OCT, and HEX.
- **REQ-06 — Indicator:** The CFX-400 shall light the lower left quarter in the home position and the lower right quarter in INV.
- **REQ-06 — INV:** WHEN the user presses A, the CFX-400 shall switch the keys between the home position and INV.
- **REQ-06 — Without effect:** WHILE the base-n mode is shown, the CFX-400 shall ignore L, the point, and EXP.
- **REQ-06 — Range error:** IF a number or a result lies outside the range of its base, THEN the CFX-400 shall show `E` and `0.`.
- **REQ-06 — DEC range:** IF a result in DEC lies outside −99999999 to 99999999, THEN the CFX-400 shall show `E` and `0.`.
- **REQ-06 — Division by zero:** IF the user divides by zero, THEN the CFX-400 shall show `E` and `0.`.
- **REQ-06 — Error held:** WHILE `E` is shown, the CFX-400 shall ignore every key but C, as in the scientific mode.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: the scientific mode of story 1, the other models, and the app.
- Not in this story: the time, the alarm, the stopwatch, and the mode order of story 3; the return to the time; the kept state; sound and light; the look true to scale; the computer keyboard; the web model.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-06 | Examples 1 to 6 of the section Base-n calculator, as printed | `32767.` DEC; `3771.` HEX; `18.` HEX; `5d.` HEX; `6.` HEX; `FFFFFFE4.` HEX | Automated test, source manual |
| REQ-06 | C in the scientific mode with `0.`; then C again in base-n | `C2`, then `0.` with `DEC`; `C1`, then `0.` with the unit of before | Automated test and plugin test, source manual and own choice |
| REQ-06 | 5 Min in the scientific mode, to base-n and back, MR | `5.` with `M` | Automated test, source own choice |
| REQ-06 | `2` in BIN; `9` in OCT; `A` in DEC | The digit does nothing | Automated test, source own choice |
| REQ-06 | `7 ÷ 2 =` in DEC; `2 + 3 × 4 =` in DEC; `6 OR 1 AND 3 =` in HEX | `3.`; `14.`; `7.` | Automated test, source own choice |
| REQ-06 | `12 + + 3 =`, then `10 =` in DEC | `15.` with `K`, then `22.` with `K` | Automated test, source own choice |
| REQ-06 | `1` NEG in DEC, BIN, OCT, HEX | `-1.`; `11111111.`; `77777777.`; `FFFFFFFF.` | Automated test, source manual and own choice |
| REQ-06 | `99999999 + 1 =` in DEC; `1111111 + 1 =` in BIN; HEX `7FFFFFFF` then DEC; `200` DEC then BIN | `E` and `0.` each time | Automated test, source manual and own choice |
| REQ-06 | `1 ÷ 0 =` in DEC | `E` and `0.` | Automated test, source own choice |
| REQ-06 | A, A A; L; point; EXP in INV | Indicator lower right, then lower left; nothing changes | Automated test, source manual and own choice |
| REQ-06 | `E` shown; each key and button; then C | Nothing changes; C shows `0.` with the base of before | Automated test, source own choice |
| REQ-06 | Every key in home and INV, clicked in the plugin | The same display as the engine | Plugin test |
| INV-1, INV-3, INV-4 | The files of the story; the engine; the app | No scan or logo; no user interface, clock, or static state in the engine; no CFX-400 code in the app | Review |

Verify: In the app, C on a cleared display opens the base-n mode, and the six examples of the manual pressed by mouse show their printed results.

## References

- parent — _bmad-output/epic-casio-cfx400/epic-casio-cfx400.md, section Requirements
- behaviour — _bmad-output/epic-casio-cfx400/cfx400-behaviour.md, sections Buttons and keys, Base-n calculator, Own choices
- manual — Casio, Module No. 463 User's Guide, pp. 2, 11 to 13, 17: <https://raredigitalwatches.com/manuals/cfx_40.pdf>
- sibling — _bmad-output/epic-casio-cfx400/tickets/story-users-calculate-on-a-casio-cfx-400.md and its plan

## Notes

- Risk: low, because the manual prints six examples and integer arithmetic leaves little open; the ranges and the priority are own choices.
- Decision: 2026-12-28, Until story 3, C with a cleared display switches between the scientific and the base-n mode, with `C2` and `C1`. Story 3 puts the time, the alarm, and the stopwatch into the order. The user approved it.
- Decision: 2026-12-28, A result in DEC outside ±99999999 is an error, because the display has 8 digits; HEX, OCT, and BIN keep 32, 24, and 8 bits. A conversion that does not fit its base is an error. The user approved it.
- Decision: 2026-12-28, × ÷ before + −, these before AND, AND before OR and XOR; equal ones from left to right; constants only for + − × ÷. The user approved it.
- Decision: 2026-12-28, The hex digits show as `A b C d E F`; the home position lights lower left, INV lower right. The user approved it.
- Decision: 2026-12-28, `C1` and `C2` stay until the next key or for 1 s; the plugin keeps the time, not the engine. The user approved it.
