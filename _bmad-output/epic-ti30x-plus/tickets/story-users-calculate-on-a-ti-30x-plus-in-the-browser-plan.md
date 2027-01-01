---
title: 'Users calculate on a TI-30X Plus in the browser'
type: feature
ticket: '8'
created: '2027-01-01'
status: built
baseline_revision: 'c39da2f8596fa28fe9890c3bfc217d72976bb194'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/ti30x-look.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-calculate-on-a-ti-30x-plus-in-the-browser.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-29, REQ-31, REQ-32, INV-1, INV-2, INV-3, INV-4

**Problem:** The web version has no TI-30X Plus; the calculator exists only on the desktop.

**Approach:** Port the C# engine and the drawing of the plugin to `models/ti-30x-plus` in the repository `calcseum-models`, with all functions, the computer keyboard, and the state kept by the browser. In Calcseum, only `models.json` and documents change.

## Boundaries & Constraints

**Always:**
- INV-1: no scan, photo, or logo; "Calcseum" stands in the place of the logo.
- INV-2: each test case names its source, the same as in C#.
- INV-3: the engine knows no page, clock, or storage. It gets the start of its random numbers and its kept text.
- INV-4: `web/src` gets no code for the TI-30X Plus.
- Decisions 2027-01-01: Z presses 2nd and Tab moves the focus; a finger in a gap presses the nearest key, the mouse nothing; the storage name is `ti-30x-plus.state`, and with two windows the last change stays; the longest sum takes at most 5 s in Chromium on the owner's computer.
- Same displays, limits, own choices, colours, and measures as on the desktop.

**Never:**
- A change of the limits for Break to gain speed. If 5 s cannot be reached, stop and ask the owner.
- Changes to the desktop app, `tests/cases`, `shared`, the messages, or other web models.
- An exchange of the state with the desktop, the upload, a release.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding. Beyond them:

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-23 | Key after the time, before any timer ran | 3 min hidden, then `3` ; on | off ; the screen of before | none |
| REQ-23 | Key that does nothing | pressed after 2 min 59 s | 3 more minutes | none |
| REQ-24 | Two windows | both change a variable, then reload | the last change | none |
| REQ-25 | State of a later format | `"format": 2` | a reset calculator | no message |
| REQ-31 | Finger beside a round corner of the arrow pad | touch ; mouse | the arrow key of this quarter ; nothing | none |
| REQ-27 | Held key repeated by the system | X | one `x` | none |

</frozen-after-approval>

## Code Map

`C` = `src/Calcseum.Ti30xPlus`, `P` = `src/Calcseum.Ti30xPlus.Plugin`, `T` = `tests/Calcseum.Ti30xPlus.Tests`, all in Calcseum and read only. `W` = `../calcseum-models`, `M` = `W/models/ti-30x-plus`.

- `C/*.cs` -- about 12,000 lines; one module for each file, same names in kebab case. Three layers:
  - numbers: `Rational`, `Ti30xNumber`, `Value`, `Forms`, `Arithmetic`, `Powers`, `Trigonometry`, `Logarithms`, `Series`, `NumberFunctions`, `ComplexNumbers`, `Probability`, `RandomSequence`, `Statistics*`, `Regression`, `Distributions`, `NumberBase`, `NumberFormat`, `BitwiseLogic`, `Ti30xError`
  - screens: `Screens*`, `Layout`, `DotFont`, `Picture`, `CellFormat`, `StatFormat`, `ClassicForm`
  - calculator: all others; `Ti30xCalculator.cs` (2920 lines), `Evaluator.cs`, `Items.cs`, `KeptStateText.cs`
- `C/Series.cs` l.91–143, `C/Evaluator.cs` `Spend` -- the work limit; port its numbers unchanged
- `T/Keys.cs` -- keys, `wait`, `reopen`, and checks of the shared cases; `T/*Tests.cs` -- the engine cases beside the file; `T/NumberFunctionTests.cs` l.200–210 -- the longest sums
- `P/Ti30xView.cs` -- held keys, time, when the state is written; `P/{CaseDrawing,KeyPlace,CalculatorKey,ArrowPad,KeyLabels,FrontLabels,LabelPart,DotDisplay,StatusFont,ComputerKeyboard}.cs` -- the drawing
- `tests/Calcseum.Ti30xPlus.Plugin.Tests/{LookTests,KeyboardTests}.cs` -- places, colours, and keys to check
- `W/models/el-531th/` -- starting point: `El531th.svelte` (held keys), `main.ts`, `index.html`, `label-part.ts`, `Label.svelte`, `extract-glyphs.py` with the same fonts, `shared-cases.ts`, `computer-keyboard.ts` (without Tab), `page.ts`, `*.e2e.ts`
- `W/models/hp-48gx/{key-places.ts,CalculatorKey.svelte}` -- touch areas
- `W/models/cfx-400/{state-store.ts,state-store.test.ts}` -- storage that can refuse
- `W/tests/shared-cases.test.ts` (names the copies), `W/tests/guide.test.ts` (names the READMEs)
- `web/public/models.json`; `README.md` (status, table, TI-30X Plus, web version, fonts), `BUILD.md` l.54, 140; `W/README.md` (table, copies, list, fonts); `CLAUDE.md`, Scope

## Tasks & Acceptance

**Execution** (after task 1, several agents build tasks 2 to 5 at the same time):
- [x] 1. `M/{key,screen,rational,ti30x-number,ti30x-error}.ts` -- keys, screen, and numbers: what all parts share; measure sums of 10,000 fractions here first -- REQ-31
- [x] 2. `M/` layer numbers with its unit tests -- REQ-32
- [x] 3. `M/` layer calculator, with `cases/ti-30x-plus.json` (copy), `shared-cases.ts`, and its unit tests -- REQ-32
- [x] 4. `M/` layer screens with its unit tests -- REQ-32
- [x] 5. `M/` drawing: glyphs with licences, labels, places, dot display, status font, `*.svelte`, `computer-keyboard.ts`, unit tests -- REQ-26, REQ-27
- [x] 6. All shared cases pass; the longest sums measured in Chromium, the times noted below -- REQ-31, REQ-32
- [x] 7. `M/{Ti30x.svelte,main.ts,index.html,state-store.ts}` -- joins the parts, with time and storage -- REQ-23, REQ-24, REQ-25
- [x] 8. `web/public/models.json` -- year `2018`, address `…/ti-30x-plus/`, width 800, height 1702, startHeight 790, last in the list -- REQ-31
- [x] 9. `M/{page.ts,operation.e2e.ts,look.e2e.ts}`, `W/tests/*` -- the browser rows, the copy named -- proof
- [x] 10. READMEs of both repositories and of the model, `BUILD.md`, `CLAUDE.md`, `ti30x-behaviour.md` (new section Web version with the decisions) -- REQ-29

**Acceptance Criteria:**
- REQ-32: Each engine case in the test code of `T` shall have a TypeScript test with the same source, except checks that read .NET types or files.
- REQ-29: `licences.txt` of the built site shall contain the licences of Source Sans 3 and Source Serif 4.
- REQ-29: No document shall still say that the web version of the TI-30X Plus is missing.
- INV-4: `git diff` of Calcseum shall show only `models.json` and documents.

## Implementation Notes

- Baseline of `calcseum-models`: `6d096fbb343d042f835502986eb2ac098fb92838`.
- The longest sums of `NumberFunctionTests.HeavyEntriesEnd`, in Chromium on the owner's computer, 2027-01-01, built code, no other work beside it:

  | Entry | Time |
  |---|---|
  | (Σ√x to 50)^1000; (Σ√x to 80)²²²; Σ(Σ√x)^1000 | below 0.05 s |
  | product of five sums of roots ÷ 400, ^1000 | 0.04 s |
  | Σ(√x + √(x+1)) to 10000 | 0.5 s |
  | Σ(336 nCr 168 ÷ 1E99) to 10000 | 0.5 s |
  | Σ with 24 × 336 nCr 168; Σ with 40 × 69!, both Break | 0.3 s; 0.2 s |
  | Σ x% with 150 ×, Break; sum( with 100 × n/d in Classic, Break | 0.5 s; 0.6 s |
  | both factorials that overflow | below 0.01 s |

- The first measurement gave up to 8.3 s. What helped, without a change of a limit or a result: a fraction whose denominator divides a power of ten is reduced by 2 and 5 only (`commonDecimalDivisor`), the binary and decimal digits are counted without text, the greatest common divisor uses the algorithm of Lehmer, and powers of sums of roots use one common denominator.
- `screen` is drawn only when it is read. The C# engine draws it after each key.
- `arcTangent` halves with fixed-point numbers of 55 places; the 13 digits of the results stay the same.
- Not ported, because they read .NET types: `EngineHasNoStaticFieldThatCanChange`, `EngineHasNoUserInterfaceAndNoStaticState`, and `ValueHasAText`.
- Compared once with the C# engine on 2027-01-01: 4000 key sequences, spliced from the shared cases and changed at random, gave the same lines, dots, cursor, and signs after each of about 226,000 keys, and the same kept state.
- By hand on 2027-01-01: with a changed display in the copy, and without the copy, `tests/shared-cases.test.ts` failed.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Evidence | Route |
|---|---|---|---|
| `Ti30x.svelte`: `performance.now()` can stand still while the device sleeps, so the calculator stays on | medium | All three checks read this clock; a locked phone is an everyday case of REQ-23 | patch: `Date.now()`, in place of the clock in the Design Notes, with a browser test |
| `ti30x-behaviour.md` l. 3 names only the stories 1 to 6 and 9 to 24 | low | The sentence contradicts the new section Web version | patch: sentence corrected |

## Design Notes

- **Interface:** `new Ti30xCalculator(randomStart, keptText?)`, `press(key)`, `switchOff()`, `screen`, `keptText`, as in C#.
- **Numbers:** `BigInteger` becomes `bigint`; its division and remainder cut toward zero as in C#. Mind what differs: records compare by value in C#, so `==`, `Equals`, `Distinct`, and keys of dictionaries need a comparison of their own; `default` values are not `undefined`.
- **Speed:** JavaScript has no built-in greatest common divisor. A plain one in `bigint` was measured on 2027-01-01 with 0.7 µs for 13 digits, 12 µs for 30, and 90 µs for 120. So reduce a fraction only where C# does, skip it when a denominator is 1, and take `number` for small values. Results stay the same.
- **Circles of imports:** the C# classes use each other. A table at the top of a module must not read another module while it loads; use functions, and no `extends` across a circle.
- **Time:** `performance.now()`; checked each second, when the page is visible again, and before each key, so a slowed timer of a hidden page does not matter.
- **State:** the JSON text of the desktop with the same checks, so that its tests can be ported. It is written after a key that changed it; a failed write goes unnoticed.
- **Dots:** one path for all dots, neighbours in a row joined, as in `DotDisplay.cs`.
- **Touch areas:** each reaches to the middle of the gap to its neighbours, and as far outward at the edge of the keyboard. They lie under all keys and take only `pointerType === 'touch'`. That of the arrow pad is divided by its diagonals.
- **Repetition:** label helpers and glyphs are repeated in the folder, as in every model there; a model stands on its own.
- Version `1.0.0`; the menu has no entries.

## Verification

**Commands:**
- in `../calcseum-models`: `npm run check`, `npm run test:unit`, `npm run build`, `npm run test:browser -- models/ti-30x-plus tests --project=chromium` -- expected: all pass
- in `web`: `npm test` -- expected: all pass, in three browsers
- by hand once: change a display in the copy, and remove the copy; `npx vitest run tests/shared-cases.test.ts` -- expected: fails both times
- no C# tests: no code there changes, and no C# test reads the documents

**Manual checks (a person):**
- A fraction and a regression on a computer and a phone; a variable after a reload; the drawing beside the desktop app.
- Order: push Calcseum first, then `calcseum-models`, and watch its run on GitHub. Upload `calcseum-models` first, then Calcseum.
