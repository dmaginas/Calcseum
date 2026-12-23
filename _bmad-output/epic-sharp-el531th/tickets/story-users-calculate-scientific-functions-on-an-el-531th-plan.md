---
title: 'Users calculate scientific functions on an EL-531TH'
type: feature
ticket: '2'
created: '2026-12-23'
status: built
baseline_revision: '681ef044fb30859fa40dc0d64a61e5a9d73c4da4'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-sharp-el531th/el531th-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-11, REQ-12, REQ-13, REQ-14, REQ-15, REQ-16, REQ-17, INV-1, INV-2, INV-3, INV-4

**Problem:** The EL-531TH calculates only with the four operations. Its keys for functions, angular units, memories, %, MDF, and RANDOM do nothing.

**Approach:** The equation gets symbols for functions and memories, the evaluation gets all priority levels that they need, and the engine gets ten memories, three angular units, and the keys that end a calculation in another way than =.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, page, or text of a manual in the repository.
- INV-2: each test case names its source: manual with example number, guide with page, or "own choice".
- INV-3: the engine runs without a user interface, a clock, and static state that changes. It takes its random numbers from outside.
- INV-4: the app and the plugin interface are unchanged.
- Exact decimal digits, never binary floating point. Each function is calculated with more digits and rounded once to 14.
- Expected values come from el531th-behaviour.md; its Own choices for story 2 apply. If an example contradicts a rule there, the example counts; report it.
- All tests of story 1 keep their expected displays, except those that show that a key of this story does nothing.

**Never:**
- Fractions, time, number bases (story 3); statistics and ALPHA with its values (story 4); the true look and the computer keyboard (story 5). Their keys still do nothing.
- Code shared with, or changes to, the other models.

## I/O & Edge-Case Matrix

"Table" is the one of this name in el531th-behaviour.md.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-11 | Functions | table [4], Further examples | the listed displays, with the forms of the upper line | none |
| REQ-11 | Minus sign | `+/−2x²=`; `(+/−2)x²=`; `8yˣ+/−2=` | `-4.`; `4.`; `0.015625` | none |
| REQ-11 | Percent | `100+200+10%`; `10+200×5%`; `25%` | `330.`; `20.`; `0.25` | none |
| REQ-11 | Exact angle | RAD: `sin π=`; `tan(π÷2)=` | `0.` | Error 2 |
| REQ-11 | Missing argument | `√=` after 81; `2+√=` | `√ANS=` and `9.` | Error 1 |
| REQ-12 | Ranges | each function of table [16] in this story, at and just outside each limit | a result | Error 2; ◀ goes to the function |
| REQ-13 | Conversions | tables [5] and [11]; then RCL X, RCL Y | the listed displays, the new unit; both values | without `,`: Error 1 |
| REQ-14 | Memories | table [6] | the listed displays; M is lit only while M is not 0 | none |
| REQ-14 | Clearing | values in M, A, Y; each row of the clearing table | as listed; OFF keeps M | none |
| REQ-14 | Playback | an equation with a memory, then ▲ | the stored equations are gone | none |
| REQ-15 | Chain | table [7]; `44+37=` ON/C `√=` | the listed displays; `9.` | none |
| REQ-16 | Modify | table [12] | the listed displays | without a result: no effect |
| REQ-17 | Random | each item with the smallest and the largest source number, then ENT | 0 and 0.999; 1 and 6; 0 and 1; 0 and 99; the next number, also in Y | ON/C ends it |

## Decisions

The user decided these on 2026-12-23, because no source shows the cases. Tests name them "own choice".

- **After ←,→:** The value in the display goes into ANS, so the calculation goes on with it.
- **After RCL:** The equation goes on with the memory: `M×5%`. ANS stays as it is.
- **Cleared display:** STO, M+, and M− use 0 (STO: manual). DRG▶ and % use ANS, like the functions after their argument.
- **RANDOM:** The upper line shows the name of the item: `RAN`, `DICE`, `COIN`, or `INT`.

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-sharp-el531th/el531th-behaviour.md` -- tables [4] to [7], [11], [12], [16], Priority, Functions and memories in the display, Own choices for story 2
- `src/Calcseum.SharpEl531th/Symbol.cs`, `Equation.cs` -- `SymbolKind`, `Text`, `IsOperation`; `Length` and `CursorColumn` count the characters of `Text`; `ContainsAnswer` decides about playback
- `src/Calcseum.SharpEl531th/Evaluator.cs` -- one pass with `_waiting` and `Level`; `Push`, `CalculateDownTo`, `ReadValue`, `CheckRange` (Error 2 from `ArithmeticException`), `Constant`
- `src/Calcseum.SharpEl531th/El531thCalculator.cs` -- `HasSecondFunction`, `PressSecondFunction`, `PressControl`, `PressInEquation`, `StartTyping`, `Calculate`, `ClearAll` (OFF, CA, and M-CLR 0 share it, but only M-CLR 0 clears M), `ShowAnswer` (adds the =)
- `src/Calcseum.SharpEl531th/{Menu,NumberFormat,Playback,El531thDisplay,El531thKey}.cs` -- menu with two screens (as Notation), display text of a number for MDF, stored equations, signs, comment "do nothing yet"
- `src/Calcseum.Hp35/Hp35Functions.cs` -- pattern for functions in fixed point with `BigInteger`: series, working digits, exact quadrants. Copy what is needed; do not reference it
- `src/Calcseum.SharpEl531th.Plugin/{DotMatrix,LiquidCrystalDisplay,El531thView}.cs` -- dots of the characters, table `Signs`, creation of the engine; `KeyPlace.cs` has all labels already
- `tests/Calcseum.SharpEl531th.Tests/Keys.cs` -- key names, regular expression `Step`, and signs of the test notation; `tests/Calcseum.SharpEl531th.Plugin.Tests/El531thWindowTests.cs` -- lists of characters and signs

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.SharpEl531th/`, `src/Calcseum.SharpEl531th.Plugin/` -- `√` and `sin` in DEG from a click to the display -- the thinnest path through all layers
- [x] `src/Calcseum.SharpEl531th/El531thFunctions.cs` -- all functions and conversions with their ranges, tested directly at the limits -- REQ-11, REQ-12, REQ-13
- [x] `src/Calcseum.SharpEl531th/{Symbol,Equation,Evaluator}.cs` -- symbols, priority levels 2 to 7, percent, place of an error -- REQ-11, REQ-12
- [x] `src/Calcseum.SharpEl531th/El531thCalculator.cs` and new files beside it -- function keys, hyp, DRG, memories, chain, the other endings, conversions, ←,→, MDF -- REQ-11, REQ-13 to REQ-16
- [x] `src/Calcseum.SharpEl531th/{El531thCalculator,Menu}.cs` -- RANDOM with a source of numbers from the constructor -- REQ-17
- [x] `tests/Calcseum.SharpEl531th.Tests/` -- each row of the tables and of the matrix, with its source -- proof
- [x] `src/Calcseum.SharpEl531th.Plugin/` -- new characters, the signs RAD, GRAD, HYP, ALPHA, M, and the random source -- the display
- [x] `tests/Calcseum.SharpEl531th.Plugin.Tests/` -- each new character and sign is drawn and differs; a function, a memory, and RANDOM by click -- proof
- [x] `README.md`, `el531th-behaviour.md` -- use of the functions; the decisions above and own choices that the build adds -- documentation

**Acceptance Criteria:**
- INV-3: The constructor of the engine shall require the source of the random numbers.
- INV-4: The folders `src/Calcseum.App` and `src/Calcseum.Plugins` shall have no change in this story.
- INV-2: All earlier tests of the other models shall pass unchanged.

## Implementation Notes

## Plan Change Log

## Review Triage Log

Pass 1, quick: 0 high, 1 medium, 3 low, 0 false, 0 maybe-false.

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | Multiples of π/2 in RAD that come from the key π are often not recognised: `sin(17π)=` is not 0, `tan(7π÷2)=` is not Error 2 | medium | patch | True: recalculated, 18 of the 50 odd k up to 99 fail for kπ ÷ 2, and 6 of 100 for kπ. The code followed the approved rule word for word, so the user decided on 2026-12-23: a tolerance of 2 units of the 14th digit. |
| 2 | mpmath is not a named source for the results with 14 digits | low | patch | True: breaks INV-2. The values are right; all were recalculated separately. The behaviour document now ranks mathematics last. |
| 3 | Two tests name the plan as their source, and the rules for π and for the playback of % are not in the behaviour document | low | patch | True: both rules stood only in the Design Notes. |
| 4 | Sources of the theories Functions and Priorities are too vague | low | patch | True: 27 rows shared one source, two rows named no rule. |

All four are patched. Two units are just enough for tan: k = 33 and 63 are exactly 2 units away. Longer calculations can still miss a multiple.

## Design Notes

- A function or a memory is one symbol with several characters, as `ANS` is already. `⁻¹` is one character in `Text`, with its own dots.
- Levels from low to high: parenthesis, sum, product, nPr and nCr, implied product of a function, functions before their argument and the sign, implied product of a value, power and root, sign in an exponent. Functions after their argument are calculated at once. A function before its argument waits as the sign does, so `sin 2Y` is sin(2Y) and `2sin30cos60` is 2 × sin 30 × cos 60.
- `π` multiplies like a memory value.
- The key that ends a calculation (=, %, STO, M+, M−, DRG▶, →rθ, →xy) is not a symbol; it is kept beside the equation. So ◀ leads into `125+10`, and playback shows `125+10%` again.
- A constant calculation starts only with =: table [6] shows `250 M+` as `250.` after `150×3 M+`.
- Percent needs the last + − × ÷ outside all parentheses and what stands on its two sides; the evaluator knows both when it reaches the end.
- The key switch in `El531thCalculator` grows; put the memories and the random state into classes of their own instead of further fields.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test Calcseum.slnx` -- expected: all pass
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: the package contains `plugins/sharp-el-531th`

**Manual checks (if no CLI):**
- Unpacked package, by mouse: one function of each kind, a memory, and RANDOM
- `git status` and the diff: no picture or page of a manual
