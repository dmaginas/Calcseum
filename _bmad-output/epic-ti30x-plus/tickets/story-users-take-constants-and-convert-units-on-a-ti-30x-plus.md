---
id: 22
type: story
title: "Users take constants and convert units on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-22]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [10]
refined: true
hitl: false
risk: low
---

# Users take constants and convert units on a TI-30X Plus

## Description

The user puts one of 20 physical constants into an entry and converts the value of an entry between 20 pairs of units, in both directions.

## Requirements

- **REQ-22 — Menu of the constants:** WHEN the user presses 2nd [constants], the TI-30X Plus shall show the menu with the tabs NAMES and UNITS.
- **REQ-22 — Two tabs:** WHEN the user changes the tab, the TI-30X Plus shall show the same 20 constants with their names or their units.
- **REQ-22 — Take a constant:** WHEN the user chooses a constant, the TI-30X Plus shall put its sign into the entry.
- **REQ-22 — Value of a constant:** WHEN an entry with a constant is evaluated, the TI-30X Plus shall calculate with the value of the guidebook.
- **REQ-22 — Constant too long:** IF a constant makes the entry too long, THEN the TI-30X Plus shall show Expression is too long.
- **REQ-22 — Menu of the conversions:** WHEN the user presses 2nd [convert], the TI-30X Plus shall show the menu CONVERSIONS with its five items.
- **REQ-22 — Page of conversions:** WHEN the user chooses an item of CONVERSIONS, the TI-30X Plus shall show its conversions in two columns.
- **REQ-22 — Take a conversion:** WHEN the user presses enter on a page, the TI-30X Plus shall put the chosen conversion into the entry.
- **REQ-22 — Convert:** WHEN an entry ends with a conversion, the TI-30X Plus shall convert the value of the whole entry.
- **REQ-22 — Decimal result:** WHEN a value was converted, the TI-30X Plus shall show it as a decimal number.
- **REQ-22 — Store:** WHEN sto→ and a variable follow a conversion, the TI-30X Plus shall store the converted value.
- **REQ-22 — Wrong place:** IF a conversion does not stand at the end of the entry, THEN the TI-30X Plus shall show Syntax.
- **REQ-22 — Leave:** WHEN the user presses clear in one of the menus, the TI-30X Plus shall show the entry as it was.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the screens of the earlier stories.
- Not in this story: complex numbers and number bases (5); the evaluation of expressions (23); the kept state (6); the true look (7).

## Verification

"Examples" is the table Examples of the guidebook for story 22. "Constants" is the table of the section Constants. "Values" is the section Values of the conversions. "Own" is the section Own choices of story 22. "Measures" is the section Measures of the constants and conversions. Default settings and an empty entry apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-22 | Every row of Examples | The listed screens (p. 55, 58, 59) | Automated test |
| REQ-22 | Each of the 20 constants alone, then enter | Its Result in Constants (p. 55, 56) | Automated test |
| REQ-22 | The constant e × 1E29 − 16021766200 | 8: the digits that the result hides count (p. 55, 56) | Automated test |
| REQ-22 | All items of NAMES and of UNITS | Name and unit of Constants, both tabs in the same order (p. 55, Own) | Automated test |
| REQ-22 | c typed from NAMES ; from UNITS ; 2 before it ; delete behind it | c ; c ; 2c with 599584916 ; the 2 alone (Own) | Automated test |
| REQ-22 | c n/d 2 ; atm ÷ 5 | 149896229 ; 20265 as decimal numbers (Own) | Automated test |
| REQ-22 | The constants c and e beside the variable c = 5 and e of the key π e i | Each keeps its own value (Own) | Automated test |
| REQ-22 | A full entry, then a constant | Expression is too long ; the entry of before after clear (p. 63) | Automated test |
| REQ-22 | Each of the 36 conversions by a factor for 1 | The results of Values (own calculation) | Automated test |
| REQ-22 | Each of the 4 temperatures for 100 ; −300 °C▸K | The results of Values ; -26.85 (own calculation, Own) | Automated test |
| REQ-22 | ⁻22 °F▸°C without parentheses ; 1+1 in▸cm | -30 ; 5.08 (p. 56, Own) | Automated test |
| REQ-22 | 1/2 as a fraction in▸cm ; √2 m▸ft | 1.27 ; 4.639808276 (Own) | Automated test |
| REQ-22 | 5 in▸cm→x, then x ; 5 in▸cm, then + 1 | 12.7 ; 13.7 (p. 56, Own) | Automated test |
| REQ-22 | 2nd [convert] 1 enter on an empty line after the result 2 | ans in▸cm with 5.08 (Own) | Automated test |
| REQ-22 | 5 in▸cm + 1 ; (5 in▸cm) ; 5 in▸cm ft▸m ; 5 in▸cm▸f◂▸d | Syntax each time (p. 56, Own) | Automated test |
| REQ-22 | English-Metric: ▼ to the last row, ▶, back up to the first row, ▲ | Four rows with ↓ while more follow, the last pair lb and kg, then CONVERSIONS on item 1 (Own) | Automated test |
| REQ-22 | clear and 2nd [quit] in each menu and on a page, with 12+ on the line | 12+ (Own) | Automated test |
| REQ-22 | In the data editor: 5 in▸cm in a cell ; L1 °C▸°F as a formula of L2 with 8, −1, 4 in L1 | 12.7 ; 46.4, 30.2, 39.2 (p. 48, 49, Own) | Automated test |
| REQ-22 | f(x)= with 2c ; with x in▸cm ; `op=` with in▸cm for 5 | The value for x = 1 ; Syntax ; 12.7 with n=1 (Own) | Automated test |
| REQ-22 | CLASSIC: 2c ; 5 in▸cm | The same results (Own) | Automated test |
| REQ-22 | The menus, a page, and an entry with a constant and a conversion | As Measures says, in our own font | Automated test |
| REQ-22 | Every case of the earlier stories | Same screens | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user types ( 200 ), presses 2nd [convert] ▼ ▼ ▼ ▼ enter ▶ enter enter, and sees 720000000 below (200) kWh▸J.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Constants, Conversions of units, Examples of the guidebook for story 22, Own choices of story 22
- factors — <https://www.nist.gov/pml/special-publication-811/nist-guide-si-appendix-b-conversion-factors/nist-guide-si-appendix-b8>, NIST SP 811, Appendix B.8
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-repeat-a-stored-operation-on-a-ti-30x-plus.md

## Notes

- Risk: low, because both menus only add symbols to an entry; a wrong factor shows in the test of its own row.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
- Split off from story 4 on 2026-12-31.
- Decision: 2026-12-31, the owner approved this ticket and the own choices of story 22, as one story: both menus are small and change the same files.
