---
id: 5
type: story
title: "Users calculate with complex numbers on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-21]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [11]
refined: true
hitl: false
risk: medium
---

# Users calculate with complex numbers on a TI-30X Plus

## Description

The user types complex numbers with i or with ∠, calculates with them, stores them, and sees the results in the format of the MODE menu, a+bi or r∠θ.

## Requirements

- **REQ-21 — Format set:** WHEN the user sets REAL, a+bi, or r∠θ in the MODE menu, the TI-30X Plus shall keep this format.
- **REQ-21 — Complex input:** WHEN an entry holds i or ∠, the TI-30X Plus shall calculate it as a complex number.
- **REQ-21 — Operations:** WHEN complex numbers are added, subtracted, multiplied, divided, squared, cubed, or inverted, the TI-30X Plus shall give the complex result.
- **REQ-21 — Result format:** WHEN a result is not real, the TI-30X Plus shall show it in the set format, a+bi under REAL.
- **REQ-21 — Real result:** WHEN a result is real, the TI-30X Plus shall show it as a real number.
- **REQ-21 — Root of a negative number:** WHILE a+bi or r∠θ is set, √ of a negative number shall give an imaginary result.
- **REQ-21 — Exact parts:** WHEN a part of a complex result can be exact, the TI-30X Plus shall show this part exactly.
- **REQ-21 — Menu:** WHEN the user presses 2nd [complex], the TI-30X Plus shall show the menu of its eight items.
- **REQ-21 — Functions:** WHEN angle(, abs, conj(, real(, or imag( is evaluated, the TI-30X Plus shall give the value of the guidebook.
- **REQ-21 — Conversion:** WHEN an entry ends with ▸r∠θ or ▸a+bi, the TI-30X Plus shall show the result in that form.
- **REQ-21 — Variables:** WHEN a complex result is stored, the variable shall keep the complex value.
- **REQ-21 — Real argument:** IF a function that takes only real numbers gets a complex argument, THEN the TI-30X Plus shall show Invalid data type.
- **REQ-21 — Real input:** IF a cell or a field gets a complex value, THEN the TI-30X Plus shall show Input must be Real.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the real results of the earlier stories.
- Not in this story: number bases and the menu LOGIC (24); the kept state (6); the true look (7).

## Verification

"Examples" is the table Examples of the guidebook for story 5. "Own" is the section Own choices of story 5. "Measures" is the section Measures of the complex numbers. Default settings and an empty entry apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-21 | Every row of Examples | The listed screens (p. 55, 60, 61) | Automated test |
| REQ-21 | MODE: a+bi, then r∠θ, then REAL | Each inverted in the row Complex; no sign in the status line (p. 2, 4) | Automated test |
| REQ-21 | (1+2i)+(3−i) ; (1+2i)(3−i) ; (1+2i)÷(1−i) ; i² ; (1+i)³ ; (1+i)⁻¹ | 4+i ; 5+5i ; −1/2+3/2 i ; −1 ; −2+2i ; 1/2−1/2 i (p. 59, Own) | Automated test |
| REQ-21 | (1+i)(1−i) ; i×0 | 2 ; 0, both real (Own) | Automated test |
| REQ-21 | √(−4) under REAL ; under a+bi ; under r∠θ in RADIAN | Domain ; 2i ; 2∠π/2 (p. 6, 59) | Automated test |
| REQ-21 | 3+4i under r∠θ in DEGREE ; −5 under r∠θ | 5∠53.13010235 ; −5 (Own) | Automated test |
| REQ-21 | 1+√2 i ; √2+√2 i, then ◂▸≈ | 1+√2i ; 1.414213562+1.414213562i (p. 55, Own) | Automated test |
| REQ-21 | imag(5−6i) ; abs(3+4i) in CLASSIC ; angle(−1) in DEGREE | −6 ; 5 ; 180 (p. 60, Own) | Automated test |
| REQ-21 | conj(3∠π/4) under REAL in RADIAN ; under r∠θ | the a+bi form ; 3∠−π/4 (p. 59) | Automated test |
| REQ-21 | 3+4i▸r∠θ+1 ; (3+4i▸a+bi) | Syntax each time (p. 60, Own) | Automated test |
| REQ-21 | 5▸r∠θ ; 5▸a+bi | 5∠0 ; 5 (Own) | Automated test |
| REQ-21 | 3+4i→x, then x, then RECALL VAR | 3+4i ; `1:x=3+4i` (p. 11, 59) | Automated test |
| REQ-21 | sin(i) ; min(i,7) ; ln(i) ; e^(i) ; 2^i ; i! ; round(i,2) | Invalid data type each time (p. 64, Own) | Automated test |
| REQ-21 | i in a cell of the data editor ; in a field of DISTR ; f(x)=x+i in the table | Input must be Real ; Input must be Real ; the cell as a value that is not defined (p. 50, 64, Own) | Automated test |
| REQ-21 | i ▸f◂▸d ; i in▸cm ; i ▸DMS | Invalid data type each time (Own) | Automated test |
| REQ-21 | (1+i)÷0 ; 1E99i×10 | Division by 0 ; Overflow (Own) | Automated test |
| REQ-21 | 1.234567891+9.876543219i | A result wider than a line, as Own says | Automated test |
| REQ-21 | FIX 2: 1.234+5.678i ; SCI: 1000i ; FIX 2: 1÷3+i | 1.23+5.68i ; 1E3i ; 1/3+i, exact (p. 4, 5, Own) | Automated test |
| REQ-21 | i alone ; 2+i, then ◂▸≈ ; then 2nd [answer] × i | i ; 2+i◂▸ with 2+i ; −1+2i (D18, Own) | Automated test |
| REQ-21 | The menu, ▼ to its last item, clear | Three items with ↓, the last `8:imaginary`, the entry as it was (p. 60, Own) | Automated test |
| REQ-21 | CLASSIC: the examples of p. 60 and 61 | The same results, in one line (Own) | Automated test |
| REQ-21 | The menu, ∠, and a complex result | As Measures says, in our own font | Automated test |
| REQ-21 | Every case of the earlier stories but those that expect Syntax for i | Same screens | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user sets RADIAN, types 5 2nd [complex] enter 3 π n/d 2 ▶ 2nd [complex] 5 enter, and sees `5∠3π/2▸a+bi` with -5i.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Complex numbers, Examples of the guidebook for story 5, Own choices of story 5
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-evaluate-expressions-for-asked-values-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because complex values reach the evaluator, the exact forms, the variables, and every function; a wrong part shows in the cases of the examples.
- Decision: 2026-12-31, story 5 also tests the second half of the example of p. 55, which story 23 leaves out.
- Split off the number bases (24) on 2026-12-31.
- Decision: 2026-12-31, the owner approved this ticket and the own choices of story 5.
- The earlier own choices that give Syntax for i "until story 5" end with this story; their cases change to the new rules.
