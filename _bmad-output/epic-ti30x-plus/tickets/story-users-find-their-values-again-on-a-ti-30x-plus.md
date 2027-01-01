---
id: 6
type: story
title: "Users find their values again on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-23, REQ-24, REQ-25]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [4, 10, 11, 12, 16, 20, 21]
refined: true
hitl: false
risk: medium
---

# Users find their values again on a TI-30X Plus

## Description

The user closes the app, opens it again, and finds variables, lists, modes, and history as before. The calculator also switches off and on, by its keys and after three minutes without a key.

## Requirements

- **REQ-23 — Switch off:** WHEN the user presses 2nd [off], the TI-30X Plus shall show an empty display without a status line.
- **REQ-23 — Switch off by itself:** WHEN no key was pressed for 3 minutes, the TI-30X Plus shall show an empty display without a status line.
- **REQ-23 — Other keys:** WHILE the TI-30X Plus is off, it shall ignore every key but on.
- **REQ-23 — On after 2nd [off]:** WHEN the user presses on after 2nd [off], the TI-30X Plus shall show the home screen with an empty entry.
- **REQ-23 — On after three minutes:** WHEN the user presses on after the three minutes, the TI-30X Plus shall show the screen of before.
- **REQ-23 — Memory while off:** WHILE the TI-30X Plus is off, it shall keep its variables, lists, modes, history, and `ans`.
- **REQ-24 — Kept state:** WHEN the user opens the TI-30X Plus again, it shall have everything that the section Own choices of story 6 lists as kept.
- **REQ-24 — Same values:** WHEN a value is read from the kept state, the TI-30X Plus shall calculate with the same value as before.
- **REQ-24 — Screen after opening:** WHEN the user opens the TI-30X Plus again, it shall show the home screen with an empty entry.
- **REQ-24 — Time of writing:** WHEN a key changes what is kept, the TI-30X Plus shall write the kept state.
- **REQ-25 — Damaged state:** IF any part of the kept state is damaged, THEN the TI-30X Plus shall start as after a reset.
- **REQ-25 — No state:** IF there is no kept state, THEN the TI-30X Plus shall start as after a reset.
- **REQ-25 — Failed write:** IF the kept state cannot be written, THEN the TI-30X Plus shall go on without a message.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: the other models and their files, the app, and every result of the earlier stories.
- Not in this story: the contrast, the battery, and the solar cell (non-goals of the epic); the true look and the computer keyboard (7); the kept state in the browser (8).

## Verification

"Own" is the section Own choices of story 6 of ti30x-behaviour.md. `wait` and `reopen` are its two words for the three minutes and for a new start. Default settings and an empty entry apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-23 | 1+2 enter, 4, 2nd [off] ; 5 ; on ; ▲ | `<off>` ; `<off>` ; the empty home screen ; 1+2 with 3, the result marked (p. 1, Own) | Automated test |
| REQ-23 | 2nd [off] in each menu, at an error, in the history, in the data editor, on each page, and in the table, then on | The empty home screen each time (Own) | Automated test |
| REQ-23 | A page of f(x) with the text 2x, 2nd [off], on, then f(3) | 6 (Own) | Automated test |
| REQ-23 | 12+, wait, 3, on, 3 enter | `<off>` after wait and after 3 ; 12+ with its cursor ; 15 (p. 1) | Automated test |
| REQ-23 | wait, then on, in a menu, at an error, in the data editor, on a page, and in the table | The same screen as before (p. 1, Own) | Automated test |
| REQ-23 | 2nd, wait, on, 1 ; π, wait, on, π | 1 ; ππ (Own) | Automated test |
| REQ-23 | In the view: a key after 2:59 minutes, then 2:59 and 3:00 minutes without a key | On, on, off (Own) | Automated test with a clock of the test |
| REQ-23 | 5 sto→ x enter, 2nd [off], on, x enter, 2nd [answer] enter | 5 ; 5 (p. 1, 8) | Automated test |
| REQ-24 | Each of the eight variables with one kind of value, reopen: a whole number, 1/3, √2, 5π/6, 2÷3 as a decimal, 1E−99, 1+2i, a negative number | RECALL VAR and a calculation as without reopen (Own) | Automated test |
| REQ-24 | Three lists, one of 50 elements, one with a formula, reopen ; then an element of its source list is changed | The same lists ; the formula calculates again (Own) | Automated test |
| REQ-24 | 1-Var, 2-Var, and each regression, reopen | The same StatVars, and x′( and y′( give the same (p. 30, Own) | Automated test |
| REQ-24 | Every setting of the MODE menu changed, reopen | The same settings and status line (p. 1, Own) | Automated test |
| REQ-24 | 37 entries with each template, in MATHPRINT and CLASSIC, and results of each form, reopen | The same history, and each line can be pasted (p. 1, Own) | Automated test |
| REQ-24 | f(x), g(x), TABLE SETUP, `op=`, and `Expr=`, each set, reopen | The same texts and the same table (Own) | Automated test |
| REQ-24 | `*2` stored, 2nd [op] twice, reopen, 2nd [op] | The counter n=3 (Own) | Automated test |
| REQ-24 | 2÷4 with ◂▸≈, reopen, ◂▸≈ ; 2÷3 enter, reopen, ans×3 | As without reopen, each time (Own) | Automated test |
| REQ-24 | 5→rand, rand, reopen, rand | 0.727898606, as without reopen (Random numbers, Own) | Automated test |
| REQ-24 | 12+ unfinished, reopen ; a menu open, reopen | The empty home screen each time (Own) | Automated test |
| REQ-24 | 2nd [reset] 2, reopen | A reset calculator (p. 11) | Automated test |
| REQ-24 | All shared cases of the earlier stories, the state written and read at each end | The state read gives the same state again | Automated test |
| REQ-25 | No file ; an empty one ; no JSON ; a part missing ; 51 elements ; 38 entries ; five levels ; an unknown symbol ; a later format | A reset calculator each time, no exception (Own) | Automated test |
| REQ-25 | The folder cannot be written | The calculator works on (Own) | Automated test |
| INV-3 | The engine | No clock, no file, and no static mutable field | Review |
| INV-4 | The app | No change | Review |

Verify: The user stores 1/3 in x and 5 in L1(1), closes the app, opens it again, and sees `1:x=1/3` in RECALL VAR and 5 in the data editor.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Power and kept memory, Own choices of story 6, Clearing
- pattern — _bmad-output/epic-casio-cfx400/epic-casio-cfx400.md, the kept state of the CFX-400

## Notes

- Risk: medium, because the kept state reaches every part of the engine; a part that is left out shows in the cases of reopen.
- Decision: 2026-12-27, the state is kept after the app or the browser is closed (epic).
- Decision: 2027-01-01, the owner approved this ticket and the own choices of story 6, with switching off and the kept state in one story.
