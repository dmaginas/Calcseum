---
title: 'The tests share the cases of the EL-531TH'
type: refactor
ticket: '13'
created: '2026-12-26'
status: built
baseline_revision: '53597ad9e8e8ef48ec61ede091d59abe20b659d8'
route: 'full'
route_source: 'auto'
risk: 'low'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-web-version/tickets/story-the-tests-share-the-cases-of-the-el-531th.md', '_bmad-output/epic-sharp-el531th/el531th-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-11, INV-2, INV-5

**Problem:** About 700 cases of the EL-531TH that consist only of a source, keys, and displays are `[InlineData]` rows and `[Fact]` tests in the C# code. The web EL-531TH of stories 6 and 7 cannot read them there.

**Approach:** Move them unchanged into three files in `tests/cases`, and let the C# tests read them, as the MG-880 tests do with `mg-880.json`.

## Boundaries & Constraints

**Always:**
- INV-2: each case names its source. INV-5: both engines can pass the same cases.
- Group, source, and steps are taken over literally and in the old order; the group is the class without `Tests` and the method, for example `Fraction.Entering`, because several classes have methods of the same name.
- A test method with one source for all its cases gives this source to each of them.
- A case goes by its keys: first into `el-531th-statistics.json` if it chooses STAT in the menu MODE (`MODE 1`), else into `el-531th-bases.json` if it presses ▶BIN, ▶PEN, ▶OCT, ▶HEX, or ▶DEC, else into `el-531th.json`. Showing the menu (`MODE[_NORMAL STAT|…]`) is not choosing STAT.
- The knowledge in the comments of the moved tests and their `<summary>` stays, in the documentation of the record for a case.
- Every failure message of `Keys.Check` names the case: group, source, and the whole steps.

**Never:**
- Change the engine, the plugin, an expected display, the notation, or another file in `tests/cases`.
- Move a case that calculates its keys (`new string`, `Repeat`, `$"…{…}"`), repeats them in a loop over computed keys, takes other parameters (bools, numbers, modes), or checks something other than a display (`CursorForm`, `Display.Number`, a thrown exception). `FunctionLimitTests` and `StatisticsDataTests` stay whole.
- Touch `web` or the repository `calcseum-models`; the copies there belong to stories 6 and 7.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-11 | All cases | The moved cases of the three files | Each shows its displays | No error expected |
| REQ-11 | Wrong display | `1+2=[4.]` | The test fails | The message names group, source, and steps, and `shows 3.` |
| REQ-11 | Unknown key | `1?2=[3.]`, and `1+2=[3.]?` | The test fails | The message names group, source, and steps, and `unknown key` |
| REQ-11 | No display | `1+2=` | The test fails | The message names group, source, and steps, and `no display` |
| INV-2 | No source | `source` missing, null, or blank | The tests fail | A missing or null field fails while the file is read |
| REQ-11 | Lost case | Fewer cases in a file than moved | The test for completeness fails | — |
| REQ-11 | Wrong file | A case of `el-531th.json` with `MODE 1` or ▶BIN … ▶DEC; one of `el-531th-bases.json` with `MODE 1` | The test for completeness fails | — |

</frozen-after-approval>

## Code Map

- `tests/Calcseum.SharpEl531th.Tests/*Tests.cs` -- the theories to move have the form `(string source, string steps) => Keys.Check(source, steps)` or `(string steps) => Keys.Check("<fixed source>", steps)`, in CalculationTests, EntryTests, FractionTests, FunctionTests, ManualTests, MemoryTests, TimeTests, NumberBaseTests, StatisticsTests. Some `[InlineData]` strings are joined with `+` over several lines, and some theories (`ErrorHasItsPlace`, `MinusSign`, `Arithmetic`, `Limits`, `ExamplesOfTheGuide` …) fix the source in the method.
- The `[Fact]` tests to move, each only literal `Keys.Check` calls on new calculators: `Calculation.LongExponentOfAnEditedNumber` (3 cases), `Function.PercentIsRoundedOnce`, `Manual.Playback`, `Manual.Chain`, `Manual.NumberUnderEntryIsOnlyInTheLowerLine`, `Manual.ExponentHasTwoDigitsInTheEquation`, `Manual.DisplayAfterTheStart`, `Statistics.ExampleOfDataCorrection`, `Statistics.NormalModeHasNoStatistics` (2 cases), and `NumberBase.ExamplesOfTheManual` (see Design Notes). Check the rest of the `[Fact]` tests once more against the Never rule.
- Stay: theories with bools, numbers, or modes (`Entry.Clearing`, `Memory.Clearing`, `Entry.OldestEquationsGoFirst`, `Statistics.CalculatedRegressions`, `DataAreLimited`, `AvailableValues`, `KeysWithoutMeaningChangeNothing` …), `Memory.StoredEquationsAreCleared`, `NumberBase.ClearingEndsTheBase`, `NotationHasNoInfluence` (keys built from the parameter), `Entry.OverwriteModeStaysUntilReset`, `Time.MinutesHaveTheirOwnMark`.
- `tests/Calcseum.SharpEl531th.Tests/Keys.cs` -- `Check(calculator, source, steps)`; its messages for an unknown key and a missing display do not name the source. Other tests call it with a calculator and keep working.
- `tests/Calcseum.CasioMg880.Tests/SharedCase.cs`, `Mg880CalculatorTests.cs`, `Keys.cs`, `.csproj` -- the pattern: record with `ReadAll`, strict `JsonSerializerOptions`, theory over `MemberData`, completeness test, broken-case test, `<None Include="..\cases\…" CopyToOutputDirectory="PreserveNewest" />`.
- `tests/cases/mg-880.json` -- the format: one case per line, UTF-8, `×`, `÷`, `−` and the other signs not escaped.
- `BUILD.md` line 51–59 -- the table of the case files; add the three new ones.

## Tasks & Acceptance

**Execution:**
- [x] `tests/cases/el-531th.json`, `el-531th-bases.json`, `el-531th-statistics.json` -- create them with a script from the baseline: read the values by reflection from the built test assembly (this resolves `+` and constants), or with a C# parser; never by hand -- a script loses no row and makes no typing error
- [x] `tests/Calcseum.SharpEl531th.Tests/Calcseum.SharpEl531th.Tests.csproj` -- copy the three files to the output
- [x] `tests/Calcseum.SharpEl531th.Tests/SharedCase.cs` -- the record with `ReadAll(file)`; its documentation names the sources (M, G p., own choice, mathematics), the requirement of each group, and the remarks of the old comments
- [x] `tests/Calcseum.SharpEl531th.Tests/SharedCaseTests.cs` -- one theory per file over the shared cases; the test for completeness per file (at least the moved count, group and source not blank, the file rule of the matrix); the broken-case test of the matrix
- [x] `tests/Calcseum.SharpEl531th.Tests/*Tests.cs` -- remove the moved theories and facts; keep the class summaries that the remaining tests need
- [x] `tests/Calcseum.SharpEl531th.Tests/Keys.cs` -- name the case (group, source, whole steps) in every failure message, as the MG-880 does
- [x] `BUILD.md` -- add the three files to the table

**Acceptance Criteria:**
- REQ-11: WHEN the cases of the baseline commit are compared with the three files by a second script, written independently of the move, the comparison shall find the same triples of group, source, and steps in the same order.
- REQ-11: The cases in the three files shall be as many as the moved `[InlineData]` rows plus the `Keys.Check` calls of the moved facts (`ExamplesOfTheManual` counts once).
- REQ-11: WHEN `dotnet test tests/Calcseum.SharpEl531th.Tests` runs, it shall report the baseline count, less the moved test cases, plus the shared cases and the new tests; the implementer notes all these counts.
- REQ-11: The C# test code shall contain no `[InlineData]` or `[Fact]` case of only a source, literal keys, and displays, except the invented broken ones.

## Implementation Notes

- The files were made by a test in a scratch copy of the baseline test project: by reflection it invoked each moved theory row and fact, and a recording `Keys.Check` took source and steps; it also asserted that each row presses exactly its `steps` literal. A second script in Python, written apart from it, parsed the baseline sources with `git show` and found the same triples in the same order in all three files.
- Cases: `el-531th.json` 424, `el-531th-bases.json` 97, `el-531th-statistics.json` 64, together 585 = 572 moved `[InlineData]` rows + 13 `Keys.Check` calls of the 10 moved facts (`ExamplesOfTheManual` once).
- `dotnet test tests/Calcseum.SharpEl531th.Tests`: baseline 884; less 582 moved tests (572 rows + 10 facts) = 302; plus 585 shared cases and 21 new tests (3 completeness, 7 file rule, 4 missing or added field, 3 blank group or source, 4 broken cases) = 908, all pass.
- `ManualTests.cs` is gone, because all its tests moved.
- By hand on the copies in the output folder: a changed display in each file, `?`, a missing display, a missing source, and a blank source each failed and named the case; the copies were restored afterwards.

## Plan Change Log

## Review Triage Log

### Pass 1 (quick, 2026-12-26): high 0, medium 0, low 2, false 0, maybe-false 0

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `Assert.InRange` in `ReadNumber`/`ReadBothLines` and exceptions of the engine do not name the case | low | rejected | True, but xunit names the theory row (group, source, steps) of a failing shared case, so the case is still found; it needs an overflow of the display, and the fix needs a new parameter or a wrapper. |
| `ChoosesStatistics` misses `MODE[…] 1` | low | patch | True; no moved case has this form (reviewer searched). The regex now allows displays and signs between MODE and 1, with a row in `CaseGoesIntoItsFile`. |

## Design Notes

`NumberBase.ExamplesOfTheManual` presses its literal rows one after the other on one calculator. Joined by spaces into one case, the steps press the same keys and check the same displays; so it moves as one case, and story 7 gets the examples of the manual. Its comment ("a row begins with ON/C unless it says then") goes into the documentation.

`SharedCase` is repeated for each model instead of a common test library, as for the MG-880: it is short, and the tests of each model stand alone. Its reader takes the file name, because there are three files.

## Verification

**Commands:**
- `dotnet test tests/Calcseum.SharpEl531th.Tests` -- expected: passes; the counts of the three files and of all tests noted
- `dotnet test Calcseum.slnx` -- expected: passes, once before the commit

**Manual checks (if no CLI):**
- Once by hand on a copy in the output folder: a changed display in each file, the key `?`, a missing display, a missing source each make the tests fail and name the case.
