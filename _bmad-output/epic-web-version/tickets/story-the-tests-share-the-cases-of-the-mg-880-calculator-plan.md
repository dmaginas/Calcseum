---
title: 'The tests share the cases of the MG-880 calculator'
type: refactor
ticket: '12'
created: '2026-12-26'
status: built
baseline_revision: '11a221758f5c8df1b9600eb7a75cf700a804aacb'
route: 'full'
route_source: 'auto'
risk: 'low'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-web-version/tickets/story-the-tests-share-the-cases-of-the-mg-880-calculator.md', '_bmad-output/epic-casio-mg880/mg880-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-11, INV-2, INV-5

**Problem:** The 120 calculator cases of the MG-880 are `[InlineData]` rows in the C# test code. The web MG-880 of story 4 cannot read them there.

**Approach:** Move the rows unchanged into `tests/cases/mg-880.json`, and let the C# tests read that file, as the Datamath tests do with theirs.

## Boundaries & Constraints

**Always:**
- INV-2: each case names its source. INV-5: both engines can pass the same cases.
- Group (the name of the old test method), source, and steps are taken over literally, in the old order.
- The knowledge in the comments of the moved tests stays, in the documentation of the record for a case.

**Never:**
- Change the engine, the plugin, an expected display, or another file in `tests/cases`.
- Move a case that needs time, sound, or another check than a display: the game, the melody, the sound, and the three `[Fact]` tests of the calculator stay in the code.
- Touch `web` or the repository `calcseum-models`; the copy there belongs to story 4.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-11 | All cases | The 120 moved cases | Each shows its displays | No error expected |
| REQ-11 | Wrong display | `4-6=[-3.]` | The test fails | The message names group, source, and steps |
| REQ-11 | Unknown key | `4X6=[-2.]` | The test fails | The message names group, source, and steps |
| REQ-11 | No display | `4-6=` | The test fails | The message names group, source, and steps |
| INV-2 | No source | `source` missing, null, or blank | The tests fail | A missing or null field fails while the file is read |
| REQ-11 | Lost case | Fewer than 120 cases in the file | The test for completeness fails | — |

</frozen-after-approval>

## Code Map

- `tests/Calcseum.CasioMg880.Tests/Mg880CalculatorTests.cs` -- 9 theories with 120 `[InlineData]` rows: ExamplesOfTheManuals, Constant, Operations, Percent, Clearing, Memory, Entry, ResultsAreCut, Error. Below them three `[Fact]` tests and the helper `Press`, which stay.
- `tests/Calcseum.CasioMg880.Tests/Keys.cs` -- reads the notation. The messages for an unknown key and for a missing display name only the steps, not the source. Only the calculator tests use it.
- `tests/Calcseum.CasioMg880.Tests/Calcseum.CasioMg880.Tests.csproj` -- has to copy the case file to the output.
- `tests/Calcseum.Datamath.Tests/SharedCase.cs`, `DatamathCalculatorTests.cs`, and `.csproj` -- the pattern to follow.
- `tests/Calcseum.Hp35.Tests/SharedCases.cs` -- pattern for `UnmappedMemberHandling.Disallow`, which finds misspelled fields.
- `tests/cases/datamath.json` -- the format: one case per line, UTF-8, `×` and `÷` not escaped.

## Tasks & Acceptance

**Execution:**
- [x] `tests/cases/mg-880.json` -- create it with a script from the `[InlineData]` rows, fields `group`, `source`, `steps` -- a script loses no row and makes no typing error
- [x] `tests/Calcseum.CasioMg880.Tests/Calcseum.CasioMg880.Tests.csproj` -- copy the case file to the output -- the tests read it there
- [x] `tests/Calcseum.CasioMg880.Tests/SharedCase.cs` -- add the record with `ReadAll`; its documentation explains the sources, the requirement of each group, and the remarks from the old comments -- JSON has no comments
- [x] `tests/Calcseum.CasioMg880.Tests/Mg880CalculatorTests.cs` -- replace the 9 theories by one that reads the shared cases; add the test for completeness (at least 120 cases, each with a source) -- REQ-11, INV-2
- [x] `tests/Calcseum.CasioMg880.Tests/Keys.cs` -- name the case in every failure message -- REQ-11, Case named
- [x] `tests/Calcseum.CasioMg880.Tests/Mg880CalculatorTests.cs` -- test that a wrong display, an unknown key, and a missing display fail with a message that names the case -- edge cases of the matrix

**Acceptance Criteria:**
- REQ-11: WHEN the rows of the baseline commit are compared with the file by a script, the comparison shall find the same 120 triples of group, source, and steps in the same order.
- REQ-11: The C# test code shall contain no `[InlineData]` calculator case with keys and displays, except the invented broken ones.

## Implementation Notes

- A second script, written independently of the move, finds the same 120 cases in the same order as in the baseline.
- `BUILD.md` lists `mg-880.json` in its table of the case files. This was not in the task list.
- Tried once by hand on a copy in the output folder: a missing, null, or blank source, 119 cases, a misspelled field, a wrong display, and the key `X` each make the tests fail.
- In the run of all tests, 96 tests of `Calcseum.Hp35.Tests` were skipped.

## Plan Change Log

## Review Triage Log

### Pass 1 (quick, 2026-12-26): high 0, medium 0, low 2, false 0, maybe-false 0

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| No test gives the reader a case without a source (INV-2) | low | rejected | True, but the completeness test reads the real file and fails for a missing, null, or blank source, also without the options of the reader. A test of its own needs a reader with an input. |
| A blank `group` is accepted (REQ-11) | low | patch | True. The completeness test now checks the group too. |

## Design Notes

`SharedCase` is repeated for each model instead of a common test library: it is short, the fields differ between the models, and the tests of the Datamath and the HP-35 do the same. The field `display` of `datamath.json` is left out, because no case of the MG-880 needs it.

The manual checks of the story for a changed display and the key `X` become automated tests, so that they stay.

## Verification

**Commands:**
- `dotnet test tests/Calcseum.CasioMg880.Tests` -- expected: passes, with 120 shared cases
- `dotnet test Calcseum.slnx` -- expected: passes, once before the commit; needs the .NET 10 SDK
