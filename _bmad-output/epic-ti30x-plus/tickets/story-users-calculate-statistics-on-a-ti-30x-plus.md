---
id: 16
type: story
title: "Users calculate statistics on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-15]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [3]
refined: true
hitl: false
risk: medium
---

# Users calculate statistics on a TI-30X Plus

## Description

The user calculates statistics of one or two lists, also with frequencies, goes through the values, and takes a value into an entry. The linear regression of 2-VAR STATS gives x′( and y′( for estimates. Story 17 adds the other regressions to the same menu.

## Requirements

- **REQ-15 — Menu:** WHEN the user presses 2nd [stat-reg/distr] on the home screen or in the data editor, the TI-30X Plus shall show the menu STAT-REG, DISTR.
- **REQ-15 — Setup:** WHEN the user takes 1-VAR STATS or 2-VAR STATS, the TI-30X Plus shall show its setup screen with the default lists.
- **REQ-15 — Choose:** WHEN the user presses enter on an item of the setup screen, the TI-30X Plus shall set it and go to the next row.
- **REQ-15 — Calculate:** WHEN the user presses enter on CALC, the TI-30X Plus shall show the values of the chosen lists in StatVars.
- **REQ-15 — One variable:** WHEN 1-VAR STATS was calculated, StatVars shall hold the 11 values of the section Statistics.
- **REQ-15 — Two variables:** WHEN 2-VAR STATS was calculated, StatVars shall hold the 20 values and the functions x′( and y′( of this section.
- **REQ-15 — Frequencies:** WHERE a list is chosen for FREQ, the TI-30X Plus shall count each element with its frequency.
- **REQ-15 — No sample deviation:** IF a frequency is not a whole number, THEN the TI-30X Plus shall show Error for Sx and Sy.
- **REQ-15 — Digits:** The TI-30X Plus shall show the values in StatVars with the digits of the section Digits of the values.
- **REQ-15 — Take a value:** WHEN the user takes a value of StatVars, the TI-30X Plus shall put its name into the entry of the home screen.
- **REQ-15 — Evaluate:** WHEN the user evaluates an entry with such a name, the TI-30X Plus shall use the value of the last calculation.
- **REQ-15 — Kept values:** WHEN the user takes StatVars in the menu, the TI-30X Plus shall show the values of the last calculation.
- **REQ-15 — Reset:** WHEN the user resets the calculator, the TI-30X Plus shall delete the values of StatVars.
- **REQ-15 — Nothing calculated:** IF the user takes StatVars before any calculation, THEN the TI-30X Plus shall show its message of the section Errors.
- **REQ-15 — Error:** IF the chosen lists cannot be calculated, THEN the TI-30X Plus shall show the message of the section Errors.
- **REQ-15 — Values kept after an error:** IF a calculation fails, THEN the TI-30X Plus shall keep the values of the one before.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the screens of the stories 1 to 3 and 9 to 15. The menus of these stories keep their ends: ▲ on their first item does nothing.
- Not in this story: regressions (17); list formulas and OPS (18); distributions (19); the values kept after the app is closed (6).

## Verification

"Examples" is the table Examples of the guidebook for story 16. "Own" is the section Own choices of story 16. "Measures" is the section Measures of the setup screen. "Calculated" is an own calculation. Default settings apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-15 | Every row of Examples | The listed screens | Automated test |
| REQ-15 | 1-Var of 45, 55, 55, 55: all values | n 4, x̄ 52.5, Sx 5, σx 4.330127019, Σx 210, Σx² 11100, minX 45, Q1 50, Med 55, Q3 55, maxX 55 (Own, Calculated) | Automated test |
| REQ-15 | 1-Var of 12, 13, 10, 11 with 1, 0.5, 1, 0.5 | Sx Error, σx 1.105541597, Σx 34, Σx² 389, Q1 10, Med 11.5, Q3 12 (p. 37, Own, Calculated) | Automated test |
| REQ-15 | 1-Var of 1 to 5 ; of one value 7 | Sx 1.58113883, σx 1.414213562, Q1 1.5, Med 3, Q3 4.5 (p. 40, Own) ; Sx Error, σx 0, Q1, Med, and Q3 7 (Own) | Automated test |
| REQ-15 | 2-Var of the example of p. 38: all values | ȳ 19.6025, Sy 13.98459957, σy 12.11101849, Σx 226, Σx² 13956, Σy 78.41, Σy² 2123.7391, r² 0.928162136, minY 5.3, maxY 38.45 (Calculated) | Automated test |
| REQ-15 | x = 1, 2, 4, y = 2, 3, 7, FREQ 2, 1, 3 | n 6, x̄ 2.6666666666, Sx 1.505545305, Σxy 94, a 1.7058823529, b 0.1176470588, r 0.9946917938 (Calculated) | Automated test |
| REQ-15 | Entry b after p. 38 ; 2 b ; b in FIX 2 | -18.66637321 ; twice this ; `-18.67`, also in StatVars (p. 38, Own) | Automated test |
| REQ-15 | y in 2-Var all equal ; x all equal | a 0, r Error, x′(1) Division by 0 ; a, b, r Error, y′(1) Statistics (Own) | Automated test |
| REQ-15 | ▲ on STAT-REG 1, again ▲ ; ▼ on the last value | ` :ExpReg ab^x` chosen (p. 40) ; the first value (Own) | Automated test |
| REQ-15 | Setup: ◀ ▶ at the ends, ▲ on the first row, ▼ after ▶ | Nothing ; nothing ; the item is not set (Own) | Automated test |
| REQ-15 | 1-VAR of L2 with DATA L2 ; 2-VAR with xDATA L3 | Titles `1-Var:L2,1` ; `2-Var:L3,L2,1` (p. 35, 38) | Automated test |
| REQ-15 | A list changed, then StatVars | The values of before (p. 30, 37) | Automated test |
| REQ-15 | ȳ in an entry after 1-Var ; Sx with Error | The message Calculate… ; Statistics (Own) | Automated test |
| REQ-15 | StatVars after a start ; after 2nd [reset] 2 | The message Calculate… (p. 11, 62) | Automated test |
| REQ-15 | Empty list ; 2-Var with 2 and 3 elements ; FREQ of another length ; FREQ −1 ; FREQ all 0 | Statistics ; Dimension mismatch ; Dimension mismatch ; Frequency: Enter FREQ≥0 ; Statistics (p. 62 to 65, Own) | Automated test |
| REQ-15 | An error of CALC, clear, then StatVars | Home screen with its entry ; the values of before (Own) | Automated test |
| REQ-15 | Elements 1E99 and 9E99, 1-Var | Overflow, because of Σx² (Own) | Automated test |
| REQ-15 | Fractions and roots in the lists: 1⁄2, √2 | The mean as a decimal number (Own) | Automated test |
| REQ-15 | Editor with an unfinished cell, 2nd [stat-reg/distr], clear, data | Home screen ; the list without the entry (Own) | Automated test |
| REQ-15 | Unfinished entry 3 + at home, then x̄ from StatVars, enter | `3+x̄` with its value (Own) | Automated test |
| REQ-15 | STAT-REG 4 to 9, enter on the others, DISTR 1 to 7 | Nothing (Own) | Automated test |
| REQ-15 | Calculation, then ans and the history | As before (Own) | Automated test |
| REQ-15 | CLASSIC: names, 2 x̄, y′(55 | As in MATHPRINT, in one line (Own) | Automated test |
| REQ-15 | Setup screen: rows, inverted items, CALC, ↑ | As Measures says, in our own font | Automated test |
| REQ-15 | Every case of the stories 1 to 3 and 9 to 15 | Same screens, except that the case Other keys of the data editor loses 2nd data | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user types the speeds and braking distances of page 38, calculates 2-VAR STATS, takes y′( from the values, types 55 ), and gets 18.58651222.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Keys of story 16, Statistics, Examples of the guidebook for story 16, Own choices of story 16
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-keep-data-in-lists-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because the values are new mathematics whose digits only a few pictures show; all other digits come from an own calculation.
- Assumption: The values of StatVars are cut off at the end of the line, and S and σ are rounded; this follows from the printed digits, not from a text.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
