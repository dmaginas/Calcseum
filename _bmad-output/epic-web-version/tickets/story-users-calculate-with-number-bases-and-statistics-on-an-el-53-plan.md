---
title: 'Users calculate with number bases and statistics on an EL-531TH in the browser'
type: feature
ticket: '7'
created: '2026-12-27'
status: built
baseline_revision: 'Calcseum 95e36532fbaa4b93551b18fbaa203b0fb16c2707; calcseum-models 753ef090091ff3d404f10cbdc67c31520a5a89fc'
route: full
route_source: auto
risk: medium
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: [_bmad-output/epic-sharp-el531th/el531th-behaviour.md, _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md, _bmad-output/epic-web-version/tickets/story-users-calculate-with-number-bases-and-statistics-on-an-el-53.md]
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-10, REQ-11, REQ-24, REQ-25, REQ-44; INV-1, INV-2, INV-3, INV-4, INV-5, INV-6, INV-7

**Problem:** On the web EL-531TH, the keys for number bases and the entry STAT do nothing, so it does less than the desktop app.

**Approach:** Port the parts of the C# engine that story 6 left out to `models/el-531th` in `calcseum-models`, run the two remaining case files and the remaining C# tests in TypeScript, and update version and documents.

## Boundaries & Constraints

**Always:** INV-1 to INV-7. The C# engine is the model for each result; `bigint` where C# uses `BigInteger` or `long`. Each expected value comes from `tests/cases` or a C# test, with its source.

**Never:** Changes to the code of Calcseum, `models.json`, `tests/cases`, `shared/calcseum.js`, the other models, or the drawing. Different displays with decimal numbers in the normal mode, except for ▶BIN … ▶DEC and STAT. Data or memories that outlive the page. New choices about the behaviour, new libraries.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-11, REQ-24 | Shared cases | Each case of the three case files | Each listed display | As listed |
| REQ-24 | Limit of BIN | 511 ▶BIN; 512 ▶BIN | `111111111`, b lit | `Error 2` |
| REQ-24 | Bits | 2ndF ▶HEX 5A OR C3 = | `db`, H lit | — |
| REQ-24 | Convert (mouse) | 2ndF ▶HEX 1AC, 2ndF ▶BIN | `1AC▶BIN`, `110101100`, b lit | — |
| REQ-24 | End of a base | CA, MODE 0, HOME, OFF, M-CLR, RESET in a base | Decimal numbers | — |
| REQ-24 | SD (mouse) | MODE 1 0, 95 DATA, 80 DATA, DATA, 75 (x,y) 3 DATA, 50 DATA, RCL x̄ | `75.71428571`, STAT lit | — |
| REQ-24 | LINE | MODE 1 1, data of example [13], RCL r | `0.995176343` | — |
| REQ-24 | Too many data | A data set above 100 items | Data unchanged | `Error 3` |
| REQ-24 | Base in STAT | ▶HEX in a statistics mode | Nothing changes | — |
| REQ-10 | Key E | E in HEX; in BIN; with decimal numbers | Digit E; nothing; Exp | — |
| REQ-10 | Other keys | Each computer key except Tab, in HEX and in a statistics mode | Same display as a click on its key | — |
| REQ-44 | Changed copy | A copy of a case file differs | The existing check fails | — |
| REQ-25 | Label | The EL-531TH is shown | Version `1.1.0` | — |

</frozen-after-approval>

## Code Map

**Source, `src/Calcseum.SharpEl531th/` in Calcseum (read only):**
- `NumberBase.cs`, `Statistics.cs`, `StatisticsFormulas.cs`, `StatisticsMode.cs` -- 640 lines, port as new modules.
- `El531thCalculator.cs` -- fields `_base`, `_statistics`, `_isModeNamed`; `Negate`, `EnterData`, `DeleteData`, `ShowItem`, `ShowSetCount`, `ShowData`, state `DataItem`, `EndingKind.Data`, and the clearing near lines 1034 to 1090. `grep -nE "_base|_statistics|_isModeNamed"` finds each branch.
- `Evaluator.cs` (base, bit operations, values and estimates of statistics, 5 pending numbers), `KeyMeaning.cs` (`CalculatorMode`, digits A to F, `HasMeaning`, labels), `Calculation.cs` (endings `ConvertBase`, `Data`, estimates), `Symbol.cs` (`Statistic`, `IsCoefficient`, texts), `NumberEntry.cs`, `Menu.cs`.

**Target, `models/el-531th/` in `../calcseum-models`:**
- The modules with the same names in kebab-case. `grep -niE "story 7|statistic|number base"` finds the gaps: `evaluator.ts:520`, `symbol.ts:123`, `el531th-calculator.ts:35` and `:404`, `key-meaning.ts`, `calculation.ts`.
- `computer-keyboard.ts` -- E looks only at `Alpha`; C# also looks at `Hexadecimal`.
- `main.ts:11`, `operation.e2e.ts:33` -- version.
- `el531th-calculator.test.ts:48-59` -- the two tests "without number bases and statistics" go.
- `shared-cases.ts` -- knows all names of keys and signs already. The drawing shows b, P, o, H, and STAT already. Both case files are there and equal; `tests/shared-cases.test.ts` checks them. Do not change these.

**Tests to port, `tests/Calcseum.SharpEl531th.Tests/`:** all of `NumberBaseTests.cs`, `StatisticsTests.cs`, `StatisticsDataTests.cs`; other files only where a case with a base or statistics was left out in story 6.

**Documents:** in `calcseum-models` `README.md:13` and `models/el-531th/README.md` (table, Limits, Test cases); in Calcseum `README.md:13` and `:258`.

## Tasks & Acceptance

**Execution** (one implementer, in this order):
- [x] 1. `number-base.ts`, `number-base.test.ts`, and the branches for bases in the engine modules -- port; run `el-531th-bases.json` -- REQ-24, REQ-11.
- [x] 2. `statistics-mode.ts`, `statistics.ts`, `statistics-formulas.ts`, `statistics.test.ts`, and their branches -- port; run `el-531th-statistics.json` -- REQ-24, REQ-11.
- [x] 3. `el531th-calculator.test.ts` -- remove the two tests, read all three case files (at least 97 and 64 new cases), add the ported tests by keys -- REQ-11.
- [x] 4. `computer-keyboard.ts`, `computer-keyboard.test.ts` -- E in HEX; a test that compares each computer key with its calculator key in HEX and in a statistics mode -- REQ-10.
- [x] 5. `main.ts`, `operation.e2e.ts` -- version `1.1.0`; the two mouse scenarios of the matrix -- REQ-24, REQ-25.
- [x] 6. Documents of both repositories, and all comments that name story 7 -- REQ-25.

**Acceptance Criteria:**
- INV-5: WHEN the same random keys are pressed, the C# engine and the web engine shall show the same displays, also in bases and statistics.
- REQ-24: WHEN data are browsed, corrected, or deleted, the web engine shall pass each ported test of `StatisticsDataTests.cs`.
- REQ-25: The documents of both repositories shall call neither bases nor statistics missing.

## Implementation Notes

- `Ending` takes an options object, because it has two more fields. `toCharacter` is now in `number-base.ts`, as in C#. The number helpers of two test files are in `test-numbers.ts`.
- The cases by keys of the C# plugin test `El531thWindowTests.cs` for bases and data are ported too.
- Random comparison: 13,000 sequences in two rounds, about 1.75 million displays, byte-identical between C# and web engine, with Errors 1 to 4, a, b, c, r, and x'. Files in the scratchpad, not committed.
- Tests: `calcseum-models` 2139 unit tests and 492 browser tests passed, 138 skipped by existing rules; `web` 226 unit tests and 357 browser tests passed, 24 skipped. Two font tests in `web/licences.test.ts` timed out beside the running browser tests and passed when repeated alone. The browser tests of `calcseum-models` need PHP in the `PATH` or in `PHP`.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): high 0, medium 0, low 1, false 0, maybe-false 0; one finding about this plan file only.

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `el531th-calculator.test.ts`: the comment names x', but the test presses y' | low | patch | Title and keys say y'. One word corrected. |
| `## Implementation Notes` is empty | — | rejected | Concerns only the plan file; the notes are now written. |

## Design Notes

- **Port 1:1:** story 6 kept the C# names, so each missing branch goes to the same place as in C#. No new structure.
- **Random comparison, once:** a throw-away console project and a script in the scratchpad press the same sequences, weighted towards ▶BIN … ▶DEC, A to F, MODE 1, DATA, (x,y), RCL, ▲, ▼, and CD. Random numbers are always the smallest. Nothing of it is committed.
- **Commits:** one in each repository. `tests/cases` stays unchanged, so the order of the pushes is free; ask before each push. Upload only `calcseum-models`.

## Verification

**Commands** (in `../calcseum-models`):
- `npm run check` and the unit tests of `models/el-531th` while building -- expected: pass.
- `npm test` once at the end, with all three browsers -- expected: pass.
- `npm test` once at the end in `web` of Calcseum, because `web/licences.ts` reads the changed `README.md` -- expected: pass. No C# test reads it.

**Manual checks:**
- The random comparison shows no difference.
