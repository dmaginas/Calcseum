---
id: 24
type: story
title: "Users calculate in number bases on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-20]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [11]
refined: true
hitl: false
risk: medium
---

# Users calculate in number bases on a TI-30X Plus

## Description

The user calculates in HEX, BIN, or OCT, converts numbers between the bases, and combines whole numbers bit by bit with the operators of the menu LOGIC.

## Requirements

- **REQ-20 — Base set:** WHEN the user sets DEC, HEX, BIN, or OCT in the MODE menu, the TI-30X Plus shall keep this base.
- **REQ-20 — Status line:** WHILE HEX, BIN, or OCT is set, the TI-30X Plus shall show H, B, or O in the status line.
- **REQ-20 — Hexadecimal digits:** WHEN the user presses 2nd [A] to 2nd [F], the TI-30X Plus shall type the digits A to F.
- **REQ-20 — Typed numbers:** WHEN an entry is evaluated, the TI-30X Plus shall read its numbers without a sign of TYPE in the set base.
- **REQ-20 — Signs of TYPE:** WHEN h, b, d, or o follows a number, the TI-30X Plus shall read this number in the base of the sign.
- **REQ-20 — Results:** WHILE HEX, BIN, or OCT is set, the TI-30X Plus shall show a result in this base with its sign.
- **REQ-20 — Negative results:** WHEN a result in HEX, BIN, or OCT is negative, the TI-30X Plus shall show its two's complement with 10 digits.
- **REQ-20 — Menu:** WHEN the user presses 2nd [base n], the TI-30X Plus shall show the menu with the tabs CONVR, TYPE, and LOGIC.
- **REQ-20 — Conversion:** WHEN an entry ends with ▸Hex, ▸Bin, ▸Dec, or ▸Oct, the TI-30X Plus shall show the result in that base.
- **REQ-20 — Logic:** WHEN and, or, xor, xnor, nand, not(, or 2's( is evaluated, the TI-30X Plus shall give the bitwise result.
- **REQ-20 — Order:** WHEN an entry holds operators of LOGIC, the TI-30X Plus shall evaluate them after + and −, with and and nand first.
- **REQ-20 — Wrong digit:** IF a number holds a digit that its base does not have, THEN the TI-30X Plus shall show Syntax.
- **REQ-20 — Range:** IF a number or a result lies outside the range of its base, THEN the TI-30X Plus shall show Overflow.
- **REQ-20 — Only in DEC:** IF expr-eval, table, convert, stat-reg/distr, or data is pressed in HEX, BIN, or OCT, THEN the TI-30X Plus shall show Change mode to DEC.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and every result of the earlier stories in DEC.
- Not in this story: the kept state (6); the true look (7).

## Verification

"Examples" is the table Examples of the guidebook for story 24. "Own" is the section Own choices of story 24. "Measures" is the section Measures of the number bases. Default settings and an empty entry apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-20 | Every row of Examples | The listed screens (p. 52 to 54) | Automated test |
| REQ-20 | MODE: HEX, then BIN, OCT, DEC | Each inverted in its row; H, B, O, then no sign in the status line (p. 2, 5) | Automated test |
| REQ-20 | The menu: ▶, ▶, ▶ ; ◀ ; clear | TYPE, LOGIC, CONVR ; LOGIC ; the entry as it was (p. 52, 53, Own) | Automated test |
| REQ-20 | HEX: A+5 ; FF×2 ; 2 xⁿ A ; 10b+1 ; 2.5d+1 | Fh ; 1FEh ; 400h ; 3h ; 3h (p. 52, Own) | Automated test |
| REQ-20 | DEC: 1Fh+1 ; ⁻FFh ; 1111110101b | 32 ; -255 ; -11 (p. 52, 53, Own) | Automated test |
| REQ-20 | HEX: 7÷2 ; −7÷2 ; 0 ; 7÷2, then ans×2 | 3h ; FFFFFFFFFDh ; 0h ; 6h (Own) | Automated test |
| REQ-20 | DEC: 12.7▸Hex ; 5▸Dec. HEX: 1F▸Dec | Ch ; 5 ; 31d (Own) | Automated test |
| REQ-20 | 511▸Bin ; 512▸Bin ; −512▸Bin ; −513▸Bin | 111111111b ; Overflow ; 1000000000b ; Overflow (Own) | Automated test |
| REQ-20 | 536870911▸Oct ; 536870912▸Oct ; −536870912▸Oct ; −536870913▸Oct | 3777777777o ; Overflow ; 4000000000o ; Overflow (Own) | Automated test |
| REQ-20 | 9999999999▸Hex ; −9999999999▸Hex ; 1E10▸Hex ; HEX: 2540BE400 | 2540BE3FFh ; FDABF41C01h ; Overflow ; Overflow (Own) | Automated test |
| REQ-20 | BIN: 12 ; DEC: A ; h ; HEX: 1.5 ; 1 EE 5 | Syntax each time (Own) | Automated test |
| REQ-20 | DEC: 12 and 10 ; 12 or 10 ; 12 xor 10 ; 12 xnor 10 ; 12 nand 10 ; not(0) ; 2's(5) | 8 ; 14 ; 6 ; -7 ; -9 ; -1 ; -5 (p. 53, Own) | Automated test |
| REQ-20 | DEC: 4 or 2+1 ; 1 or 2 and 4 ; 7 xor 1 or 1 | 7 ; 1 ; 7 (p. 10, Own) | Automated test |
| REQ-20 | 2.5 and 1 ; i and 1 ; i▸Hex ; HEX: i | Domain ; Invalid data type three times (Own) | Automated test |
| REQ-20 | 5▸Hex+1 ; (5▸Hex) | Syntax each time (p. 10) | Automated test |
| REQ-20 | A conversion of CONVR in a cell of the data editor | The value without the conversion (p. 10) | Automated test |
| REQ-20 | HEX: 2nd [expr-eval] ; table ; 2nd [convert] ; 2nd [stat-reg/distr] ; data ; each then clear | Change mode to DEC. ; then the entry as before (p. 62) | Automated test |
| REQ-20 | HEX with FIX 2, then SCI: FF ; then ◂▸≈ | FFh each time (Own) | Automated test |
| REQ-20 | x = 255, y = 1.5, then HEX: RECALL VAR, 1 ; then RECALL VAR, 2 | `1:x=FFh`, `2:y=1.5` ; pastes FFh ; types y (Own) | Automated test |
| REQ-20 | f(x)=10x, then HEX: f(2) | 14h (Own) | Automated test |
| REQ-20 | `op=` +10, then HEX: 1, 2nd [op] | 11h (Own) | Automated test |
| REQ-20 | 10 in DEC, then HEX, the line 10 pasted | The old line stays 10 with 10 ; the new one gives 10h (Own) | Automated test |
| REQ-20 | CLASSIC: every row of Examples | The same results (Own) | Automated test |
| REQ-20 | 2nd [reset] 2 in HEX | DEC is set (p. 11) | Automated test |
| REQ-20 | The status line, the operators, A to F, and the signs of TYPE | As Measures says, in our own font | Automated test |
| REQ-20 | Every case of the earlier stories but the one that keeps DEC when HEX, BIN, or OCT is chosen | Same screens | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user sets HEX, types 2nd [base n] ◀ 6 2nd [F] 2nd [F] ) enter, and sees `2's(FF)` with `FFFFFFFF01h`.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Number bases, Examples of the guidebook for story 24, Own choices of story 24
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-calculate-with-complex-numbers-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because the base reaches the reading of every number and the form of every result; a wrong part shows in the cases of the examples.
- Split off from story 5 on 2026-12-31.
- The guidebook names no range of the bases. Its pictures prove 10 digits and the two's complement; the limits are an own choice.
- The own choice of story 11 that keeps DEC "until story 24" ends with this story; its case changes to the new rules.
- Decision: 2027-01-01, the owner approved this ticket and the own choices of story 24.
