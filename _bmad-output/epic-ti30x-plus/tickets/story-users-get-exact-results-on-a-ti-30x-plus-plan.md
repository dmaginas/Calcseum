---
title: 'Users get exact results on a TI-30X Plus'
type: feature
ticket: '2'
created: '2026-12-29'
status: built
baseline_revision: '9d2fd8082b5f8faeb88182eb8c99ee1db0e7f93b'
route: 'full'
route_source: 'auto'
risk: 'high'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-get-exact-results-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-08, REQ-10, REQ-12, REQ-13, INV-1, INV-2, INV-3

**Problem:** The TI-30X Plus of story 1 shows every root and has no π: √8 gives a decimal number, and the toggle key does nothing. The stories 9, 10, and 11 need exact values and the toggle.

**Approach:** A third kind of value beside the exact rational and the decimal number: an exact irrational, either a sum of rational multiples of square roots or a rational multiple of π. The result form chooses it within the limits of the section Exact results, the π e i key types the constants by multi-tap, and ◂▸≈ adds a toggle line to the history.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md (`G p. 8`, `D21`, or `Own choice: …`); what no source shows goes under a new section "Own choices of story 2" there.
- INV-3: the engine keeps no Avalonia reference, no timer, and no static mutable field.
- Exact arithmetic on `BigInteger`; a decimal approximation of a root or of π uses far more than 13 digits before it is rounded. The values of π and e are those of p. 20 and 29.
- Story-1 cases stay, except the three that ti30x-behaviour.md marks "in story 1" (√37 shown as 6.08276253): they now expect `√{37}`, and the digits case moves to `√37 ◂▸≈`.

**Never:**
- Calculating with i (story 5): i alone gives `i`, any other entry with i gives Syntax.
- Variables and sto→ (story 10); MODE, FIX, SCI, ENG, Classic (story 11); sin, abs, and the other functions (story 9); the true look (story 7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

"Examples" and "Dn" are the table and the readings of ti30x-behaviour.md; the rows of the table Verification of the story are all binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-12, 13 | Examples of story 2 | every row | the listed entry and result | none |
| REQ-08 | Multi-tap | π e i 1–4 times, enter; π ▶ π enter | `π`; `2.718281828`; `i`; `π`; `9.869604401` (D25); ▸ in the status line while it lasts | none |
| REQ-12 | Exact roots | D20 to D21 rows | `2√3` … `99√997`, `√6`, `1+√2`, `√3+√2`, √2 over 2 | none |
| REQ-12 | Decimal fallback | √1001, √20000, √2 × π, ³√16, √8., π + 1, π², 1/π, π × 0.5, 2e | the decimals of D20c to D25 | none |
| REQ-12 | Exact π | D22, D22b rows | 5π over 6, `9999999999π`, 1001π over 1000; π/1001 decimal | none |
| REQ-12 | E in a fraction | D17 rows | 1/4; 3/2 | none |
| REQ-12 | Exact ans and f◂▸d | D24, D24b rows | `8`; `2π`; `2√2` | none |
| REQ-13 | Toggle | D18, D19 rows | the ◂▸ lines; ans `2.828427125`; lines in the history | none |
| REQ-10 | Toggle typed in a root | √8 ◂▸≈ enter; √8 2nd f◂▸d enter | Syntax (D19, D24) | clear |
| REQ-12 | Story 1 | every case | unchanged but the three √37 cases | none |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Ti30xPlus/Value.cs` -- `Value(Rational Number, bool IsDecimal)`; extend with the exact irrational form; `Combine` in `Evaluator` builds every step through it
- `src/Calcseum.Ti30xPlus/Evaluator.cs` -- `Number()` makes E decimal (`hasPoint || hasExponent`): only the point now (D17); `Primary`/`StartsOperand` get π, e, i; `Evaluate` handles the toggle symbol at the end like `Symbol.Convert`; `Combine`, `Divide`, `Negation` must keep the form
- `src/Calcseum.Ti30xPlus/Powers.cs` -- `Power`, `Root`, `ExactRoot`, `Exp`, `Ln`; the square root of an exact rational becomes a simplified surd, an integer power of a surd stays exact, anything else as now
- `src/Calcseum.Ti30xPlus/Ti30xResult.cs` -- `Choose(value, mayBeFraction, converts)`, `Fits`, `FindFraction`, `FormatDecimal`; add the exact forms and their limits, and the toggle
- `src/Calcseum.Ti30xPlus/Ti30xCalculator.cs` -- `PressAtHome` (π key, Toggle), `PressSecondAtHome` (Toggle = f◂▸d, keep), `ResultAsEntry`, `Evaluate`, `HistoryPair`, `Reset`, `_answer`
- `src/Calcseum.Ti30xPlus/Items.cs` -- `Symbol` constants; add π, e, i, and the toggle `◂▸`
- `src/Calcseum.Ti30xPlus/Entry.cs:298-310` -- what a template takes; π and e count like `ans`
- `src/Calcseum.Ti30xPlus/Layout.cs:118` `Result` -- lays out a fraction by hand; `Item`, `Root`, `Fraction` lay out rows
- `src/Calcseum.Ti30xPlus/DotFont.cs` -- glyphs; `▸` exists, π and `◂` do not
- `src/Calcseum.Ti30xPlus/Ti30xScreen.cs`, `Screens.cs:18` `Home` -- status flags; add the multi-tap sign
- `src/Calcseum.Ti30xPlus.Plugin/DotDisplay.cs:83` -- status signs as text; add ▸ at the right
- `tests/Calcseum.Ti30xPlus.Tests/Keys.cs` -- step notation; `π` presses the π e i key, `◂▸≈` and `f◂▸d` the toggle key; status list at line 149
- `tests/cases/ti-30x-plus.json` lines 8, 67, 70 -- the √37 cases; `SharedCaseTests.ExampleCases` counts group `REQ-02, 03, 05, 09, 12 Examples`
- `tests/Calcseum.Ti30xPlus.Plugin.Tests/Ti30xWindowTests.cs` -- the ▸ sign by click

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.Ti30xPlus/Items.cs`, `Ti30xCalculator.cs`, `Evaluator.cs`, `DotFont.cs` -- tracer bullet: the π e i key with multi-tap and ▸, `2 × π enter` gives `2π` and its dots -- fixes the form type and the result row
- [x] `src/Calcseum.Ti30xPlus/Value.cs`, `Evaluator.cs`, `Powers.cs` -- exact surds and π multiples through +, −, ×, ÷, negation, x², xⁿ, √, ans; E no longer decimal (D17); e always decimal; i alone -- REQ-08, REQ-12
- [x] `src/Calcseum.Ti30xPlus/Ti30xResult.cs`, `Layout.cs` -- the limits, the order of terms, the fraction forms, f◂▸d on exact forms, the result laid out as a row -- REQ-12
- [x] `src/Calcseum.Ti30xPlus/Ti30xCalculator.cs` -- ◂▸≈ on an empty line, the toggle symbol in an entry, the toggled ans, pasting exact results -- REQ-10, REQ-13
- [x] `src/Calcseum.Ti30xPlus.Plugin/DotDisplay.cs` -- ▸ in the status line -- REQ-08
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples of story 2, each row of Verification of the story, and each own choice with its source; layout tests for `2√2◂▸` and √2 over 2; the three √37 cases -- proof
- [x] `_bmad-output/epic-ti30x-plus/ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- "Own choices of story 2"; the line Values of story 1 no longer says E is decimal; state of the model -- documentation

**Acceptance Criteria:**
- INV-3: The engine shall have no Avalonia reference, no timer, and no static mutable field.
- REQ-12: WHEN the user types π × 12 x² enter, the TI-30X Plus shall show `144π`, and ◂▸≈ then `452.3893421`.
- REQ-12: The cases of story 1 shall pass unchanged, except the three √37 cases.
- INV-1: The files of the story shall contain no picture, photo, or page of the guidebook.

## Implementation Notes

- New files: `Forms.cs` (`Form`, `Surd`, `PiMultiple`: the exact irrational forms, their limits, their rows, and the search for square factors) and `Arithmetic.cs` (+, −, ×, ÷, negation on all kinds of values). `Value` got `Form` and `IsRational`; `Ti30xResult` keeps `Value`, `Answer`, `Shown`, and `IsExact`, and `Text` is derived from `Shown`.
- Besides the three √37 cases, one more case of story 1 changed: "REQ-08 2nd, Own choice: keys of later stories do nothing" pressed π and ◂▸≈, which story 2 builds; both keys were taken out of it.
- D22 reads 2nd [1/x] π after clear, but story 1 puts `ans` before 1/x on an empty line; the case types π 2nd [1/x] and n/d 1 ▼ π instead (Own choices of story 2). Whether the device puts `ans` before an operator also after clear is open.
- Settled after the build by D26 (2026-12-29): 1/x puts `ans` before it also after clear; D22 followed π x². The case of D26 was added.
- The Examples of story 2 form the group `REQ-12, 13 Examples` with six cases, which `SharedCaseTests` counts.

## Plan Change Log

## Review Triage Log

Pass 1, quick: 0 high, 1 medium, 4 low, 0 false, 0 maybe-false (5 findings).

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | One template holding i shows `i` instead of Syntax | medium | patch | True: `Evaluate` checks `items.Count == 1` on the top row, while `all` holds the descendants; √{i} has one top item. |
| 2 | `Surd.Approximate` loses digits when terms nearly cancel | low | patch | True: the places follow only the coefficients; (√2−1)^150 is multiplied out to two 57-digit terms, so a fixed 60 places leave about 4 correct digits. Rare, but a direct correction. |
| 3 | Templates now take π, e, i like ans, undocumented | low | patch | True: `Entry.CountOperand` has `Symbol { IsConstant: true }`; the own choice of story 1 lists only number, ans, parenthesis, template. |
| 4 | A fourth story-1 case changed, against the frozen constraint | low | reported to the human | True: the case "keys of later stories do nothing" lost π and ◂▸≈; the change is needed because story 2 builds both keys. The frozen block allows only the three √37 cases, so the owner decides. |
| 5 | Display table says "RAD and GRAD come with story 2" | low | patch | True: line 25 of ti30x-behaviour.md; the MODE menu is story 11 since the split of 2026-12-29. Pre-existing, a one-word fix in a file the story edits. |

## Design Notes

- **Form:** `Value` keeps `Number` (exact rational, or the 13-digit rounding of an irrational) and gets an optional exact form: `Surd` (map squarefree radicand → rational coefficient; radicand 1 is the rational part) or `PiMultiple(Rational)`. A surd that collapses to radicand 1 alone is a plain exact rational. Decimal wins over everything.
- **Steps:** surd ± surd, surd × surd (√a·√b = √ab simplified), surd ÷ a one-term surd (rationalised: 1/√2 = √2/2) stay exact; a divisor of two or more terms makes it decimal. π·q ± π·r, π·q × or ÷ a rational, and π ÷ π (rational) stay exact; π with a nonzero rational sum, π × π, π with a root, and a rational ÷ π are decimal (D21, D22). xⁿ with a whole exponent multiplies a surd out; a π multiple to a power other than 1 is decimal. √ of an exact rational p/q is √(pq)/q simplified; √ of an irrational, and every ⁿ√ that is not rational, are decimal (D23). A size guard (radicand or coefficient above 300 digits) makes it decimal, as `Value.Check` does for fractions.
- **Limits, on the result only (own choice):** each root term has a squarefree radicand of at most 1000 and a coefficient numerator of at most 99 (D20c, D20d); at most two terms, the rational one counted (own choice); the common denominator is at most 1000 (own choice, like fractions). A π multiple has a numerator of at most 10 digits (D22b, own choice above) and a denominator of at most 1000 (D22). Outside them the result is decimal and keeps its exact value for the toggle. The ÷ rule of the section Fractions applies to a non-whole coefficient, as it does to a fraction.
- **Order and text:** rational part first, then root terms by falling radicand (D21: `√3+√2`). Result text in the notation of the entry: `2√{2}`, `1+√{2}`, `√{3}+√{2}`, `{√{2}/2}`, `144π`, `{5π/6}`, `-2√{2}`; a sum with a denominator is one fraction over it (own choice). `Ti30xResult` keeps a `Row Shown`, built by the code that is `ResultAsEntry` now; `Layout.Result` lays out that row, and `Text` is its text with `⁻` as `-`. Fraction and decimal results keep their dots and text of story 1.
- **Multi-tap:** the π e i key replaces the constant just typed while the multi-tap lasts (π → e → i → π); ▶ ends it without moving the cursor, any other key ends it and works. `Ti30xScreen` gets `MultiTap`; `Keys` shows it as `▸` in `{…}`.
- **Toggle:** the calculator keeps the value of the last result and whether it is shown exact. ◂▸≈ on an empty line adds the pair (shown result as a row + `◂▸`, the other form) and sets `ans` to what it shows: decimal → 13 digits, exact → exact; with no result yet, or after `i`, it does nothing (own choice). On a non-empty line it types `◂▸`; at the end of the entry it toggles the evaluated value, elsewhere Syntax (D19). Other form: shown exact → decimal; shown decimal with an exact value → that exact form if it fits, else f◂▸d's search; a whole number stays (D18). `◂▸` is two places of the normal font, so `2√2◂▸` puts its result in the next line and `2π◂▸` keeps it beside (p. 8, 20).
- Golden: `"2nd √ 8 enter [√{8}|2√{2}] ◂▸≈ <√{8}|2√{2}; 2√{2}◂▸; |2.828427125; > ◂▸≈ [2.828427125◂▸|2√{2}] enter [2.828427125◂▸|2.828427125]"`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the rows of Examples of story 2 by mouse beside the device
- `git status` and the diff: no picture or page of the guidebook
