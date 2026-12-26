---
title: 'Users calculate with equations on an EL-531TH in the browser'
type: feature
ticket: '6'
created: '2026-12-26'
status: built
baseline_revision: 'Calcseum 5e779993f9d72d54750e7701c1baf1fcd15e6e6f; calcseum-models c390d3a6572f0bdab5bbca67100cfc1b539374ac'
route: full
route_source: auto
risk: high
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: [_bmad-output/epic-sharp-el531th/el531th-behaviour.md, _bmad-output/epic-sharp-el531th/el531th-look.md, _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md, _bmad-output/epic-web-version/epic-web-version.md]
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-23, REQ-25, REQ-27, REQ-30, REQ-31, REQ-40, REQ-44; INV-1, INV-2, INV-3, INV-4, INV-5, INV-6, INV-7

**Problem:** The web version lacks the EL-531TH, the fourth model of the desktop app.

**Approach:** Port the C# engine (without number bases and statistics) and the drawing of the plugin to TypeScript and Svelte as the external model `models/el-531th` in `calcseum-models`, with copies of the three case files; add one entry to `web/public/models.json` of Calcseum and update the documents of both repositories.

## Boundaries & Constraints

**Always:** INV-1 to INV-7. The engine calculates with `bigint` exactly as the C# engine with `BigInteger`, so the last digit is the same. Every expected value comes from `tests/cases` or from a C# test with its source. Fonts ship only as outlines in `*.glyphs.ts` with their OFL licence beside them. Memories live only while the page is open.

**Never:** number bases, logical operations, and statistics (story 7): ▶BIN, ▶PEN, ▶OCT, ▶HEX, ▶DEC leave number and equation unchanged, and STAT in the menu MODE keeps the menu shown; their keys and labels are drawn. No change to the web app of Calcseum except `models.json` and documents, to `shared/calcseum.js`, the other models in `calcseum-models`, the desktop app, or `tests/cases`. No font file, no new library.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-23 | Start | The model opens | Upper line empty, `0.`, DEG | — |
| REQ-11 | Shared cases | Each case of `el-531th.json` | Each listed display | — |
| REQ-11 | Limits | Table [16], both sides of each limit, without bases | A result inside | `Error 2` outside |
| REQ-11 | Long equation | 142 and 143 characters | A result | `Error 4` |
| REQ-23 | Bases not yet | `25`, 2ndF ▶BIN | Still `25.`, no sign of a base | — |
| REQ-23 | Statistics not yet | MODE 1, ON/C, `1+2=` | After MODE 1 still `NORMAL STAT`, STAT not lit; then `3.` | — |
| REQ-10 | 2ndF | Z, S, `0.8`, Enter | `53.13010235` | — |
| REQ-10 | T stays tan | T, `45`, Enter | `1.` | — |
| REQ-10 | Tab | Tab with the focus in the page | 2ndF not lit; the focus moves | — |
| REQ-10 | E | E after `1.5`; E while ALPHA is lit | Exp; memory E | — |
| REQ-10 | Held key | `5` held until it repeats | One `5` | — |
| REQ-09, REQ-10 | Same result each way | ( hyp cos 1.5 + hyp sin 1.5 ) x² = by mouse, touch, keyboard | `20.08553692` | — |
| REQ-08, REQ-31 | Size | 360 × 640 and 1920 × 1080 | The whole model; at most 790 high | — |
| REQ-30 | Label | Showcase | `Sharp EL-531TH, 2010s` with author, version, address | — |
| REQ-44 | Copy missing | One of the three case files missing | The check fails | — |

</frozen-after-approval>

## Code Map

**To port (C# → TypeScript), from `src/` of Calcseum:**
- `Calcseum.SharpEl531th/*.cs` -- the engine, all `BigInteger` (→ `bigint`): `El531thNumber` (14-digit mantissa, exponent ±99, ties away from zero), `El531thFunctions` (fixed point, 160 places, 50 working digits), `Evaluator`, `Equation`, `Symbol`, `KeyMeaning`, `NumberEntry`, `NumberFormat`, `El531thValue`, `Fraction`, `Sexagesimal`, `Memories`, `Playback`, `Menu`, `Calculation`, `RandomNumbers`, `AngularUnit`, `El531thKey`, `El531thDisplay`, `El531thCalculator` (1098 lines; public: constructor `(nextRandomNumber: (n) => number)`, `display`, `press(key)`). Leave out `NumberBase.cs`, `Statistics.cs`, `StatisticsFormulas.cs`, `StatisticsMode.cs` and their branches; keep the base and STAT flags in `DisplaySigns` unset.
- `Calcseum.SharpEl531th.Plugin/*.cs` -- drawing 800 × 1610, start height 790 (`El531thModel.cs`): `CaseDrawing`, `KeyPlace`, `KeyShape`, `CalculatorKey`, `KeyLabels`, `FrontLabels`, `LabelPart` (Source Sans 3 Regular/Semibold, Source Serif 4 Semibold Italic from `Assets/Fonts`, with `*-OFL.txt`), `DotMatrix`, `LiquidCrystalDisplay`, `Paint`, `ComputerKeyboard` (Tab → Z; Tab presses nothing).
- `tests/Calcseum.SharpEl531th.Tests/` -- `Keys.cs` (step notation, random numbers always the smallest), `SharedCase.cs`, and every test that is not a shared case and needs neither bases nor statistics: `FunctionLimitTests`, the remaining theories and facts of `Entry`, `Memory`, `Calculation`, `Fraction`, `Function`, `Time` tests. Not `NumberBaseTests`, `StatisticsTests`, `StatisticsDataTests`.
- `tests/cases/el-531th*.json` -- copy all three into `models/el-531th/cases`; the TS tests run only `el-531th.json`.

**Patterns to follow, in `../calcseum-models`:**
- `models/mg-880/` and `models/hp-35/` -- `index.html`, `main.ts` with `connect` (author `Dimos Maginas`, version `1.0.0`, engine line `Simulator`), `computer-keyboard.ts` with held-key set and `releaseHeldKeys`, `shared-cases.ts`, `page.ts`, `look.e2e.ts`, `operation.e2e.ts`, `test-display/`, `README.md`.
- `models/hp-35/extract-glyphs.py` -- the way to write `*.glyphs.ts` and `*.glyphs.licence.txt` from the fonts of the desktop plugin.
- `tests/shared-cases.test.ts` -- already fails when a copy differs or a file `el-531th{,-*}.json` is missing in the folder; `licences.ts` -- finds `*.glyphs.ts` and fails without the licence.
- `vite.config.ts` -- finds `models/*/index.html` by itself.

**In Calcseum:** `web/public/models.json` (new entry), `README.md` (line 13 and the web section), `BUILD.md` if it names the web models.

## Tasks & Acceptance

**Execution** (task 1 first; then 2 and 3 in parallel by two agents; then 4):
- [x] 1. `models/el-531th/key.ts`, `display.ts` -- the 49 keys as a string union with the C# names and the display record with `DisplaySigns` flags -- the contract between engine and drawing.
- [x] 2. `models/el-531th/` engine files (one module per C# class, kebab-case) and `*.test.ts` -- port the engine and the tests named above; `shared-cases.ts` runs `cases/el-531th.json` -- REQ-11, REQ-23, INV-3, INV-5.
- [x] 3. `models/el-531th/` `El531th.svelte` and drawing components, `computer-keyboard.ts`, `extract-glyphs.py`, `*.glyphs.ts` with licences, `main.ts`, `index.html`, `test-display/`, `look.e2e.ts`, `operation.e2e.ts` -- port the drawing and operation; until task 2 lands, the drawing uses a stand-in display -- REQ-07, REQ-08, REQ-09, REQ-10, REQ-27, REQ-30, REQ-31.
- [x] 4. `models/el-531th/cases/*.json` (copies), `models/el-531th/README.md`, `README.md` of `calcseum-models`; in Calcseum `web/public/models.json` (`Sharp EL-531TH`, year `2010s`, url `https://calcseum-models.emaginasion.com/el-531th/`, 800 × 1610, start height 790) and `README.md` (Z instead of Tab; bases and statistics missing) -- REQ-25, REQ-40, REQ-44.

**Acceptance Criteria:**
- REQ-23: WHEN a key sequence without bases and statistics is pressed, the web engine shall show the same displays as the C# engine.
- REQ-09: WHEN each of the 48 keys and RESET is clicked, the matching key shall be pressed.
- REQ-10: WHEN each computer key of the table except Tab is pressed, the display shall equal that after a click on its calculator key.
- REQ-07: The case, LCD, keys, labels, and signs shall have the places, sizes, and colours of el531th-look.md.
- REQ-27: The built site shall contain the OFL licence of Source Sans 3 and Source Serif 4, and no font file.
- REQ-25: The READMEs of both repositories shall name the EL-531TH as a web model of `calcseum-models`.

## Implementation Notes

- Tasks 1, 2, 4 by the implementer; task 3 by one helper agent in parallel against `key.ts`/`display.ts`.
- `arithmetic-error.ts`: `ArithmeticError` with `OverflowError` and `DivideByZeroError`; a `RangeError` of a `bigint` division by zero counts as arithmetic.
- `shared-cases.ts` knows the key names of bases and statistics, because two cases of `el-531th.json` press x', y', `n`, `a` in the normal mode.
- `tests/guide.test.ts` of `calcseum-models` checks the links of `models/el-531th/README.md` too (one line).
- Random comparison: 25,000 sequences (seeds 531 and 7), about 1.05 million displays, byte-identical between C# and web engine; files in the scratchpad `compare`, not committed.
- Case copies checked by hand: one changed display and one missing file each make `tests/shared-cases.test.ts` fail; restored.
- Story 7 must let E read HEX too (`computer-keyboard.ts`).

## Plan Change Log

## Review Triage Log

Pass 1 (quick): high 0, medium 0, low 2, false 0, maybe-false 0.

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| README of Calcseum, web section: "the computer keyboard work as in the desktop app" now covers the EL-531TH, where Z replaces Tab | low | patch | The sentence stands before the list that now names the EL-531TH; the paragraph below says the opposite. Direct correction of one sentence. |
| `key.ts` `digitOf` gives -1 for a value that is no key; `press` does not reject it, while C# does (`UnknownKeyIsRejected`, not ported) | low | patch | `index <= 9` is true for -1; `findDigit` then returns -1. The C# test that every non-base test is ported to misses. Guard, throw, and port the test. |

## Design Notes

- **Port 1:1, then cut:** each C# class becomes one module with the same names in camelCase, so story 7 can add `number-base.ts` and `statistics*.ts` beside them. Where `El531thCalculator` dispatches to bases or statistics, the web engine does nothing (▶BIN …) or keeps the menu (MODE 1). C# `ArithmeticException` → a thrown `ArithmeticError` class of the engine.
- **Random:** the calculator takes `nextRandomNumber(n)`; production uses `Math.random`, the tests return the smallest one, as `Keys.Create`.
- **Keyboard:** `KeyboardEvent.key`, upper-cased; command modifiers give nothing; `Tab` gives `undefined`, `z`/`Z` give `SecondFunction`. E reads the ALPHA sign of the display (no HEX yet).
- **Equal outputs, once:** after both tasks, an agent writes a throw-away console project in the scratchpad that references `src/Calcseum.SharpEl531th`, presses a few thousand random key sequences without bases and statistics, and prints the displays; a Vitest script in the scratchpad presses the same keys on the web engine. Both outputs must be equal. Nothing of it is committed.
- **Push order:** commit both; push Calcseum first, then `calcseum-models` (its CI reads the cases of Calcseum `main`). Upload `calcseum-models` first, then `models.json`.

## Verification

**Commands** (in `../calcseum-models`, portable Node 24 as in memory):
- `npm run check` and `npm run test:unit` while building -- expected: pass.
- `npm run test:browser -- --project=chromium` while building, then `npm test` once at the end with all three browsers -- expected: pass.
- In Calcseum: `npm test` in `web` (models.json changed) -- expected: pass; no C# test needed, because `tests/cases` and C# code stay unchanged.

**Manual checks:**
- The random-sequence comparison above shows no difference.
- A copy of a case file with one changed display makes `tests/shared-cases.test.ts` fail (once by hand, then restore).
- By a person: the web EL-531TH beside the desktop app on a computer and a phone; 3 a b/c 1 a b/c 2 + 4 a b/c 3 = shows `4r5r6.`.
