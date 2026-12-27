---
title: 'Users calculate with the original program of the HP 48GX'
type: feature
ticket: '1'
created: '2026-12-27'
status: built
baseline_revision: '4781f38683f98e558e5c0d05ba2fa739772dbf5b'
route: 'full'
route_source: 'auto'
risk: 'high'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/hp48gx-hardware.md', '_bmad-output/epic-hp-48gx/hp48gx-processor.md', '_bmad-output/epic-hp-48gx/hp48gx-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-01, REQ-03, REQ-04, REQ-05, REQ-06, REQ-08, REQ-09, REQ-29, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6

**Problem:** The Saturn processor works, but there is no HP 48GX around it: no memory, display, keys, or model in the app.

**Approach:** An engine `src/Calcseum.Hp48gx` builds the machine around the Saturn library, and a plugin `hp-48gx` shows it in a plain drawing. With the ROM file of the user, the original program calculates; without it, the display says that it is missing. Section numbers below are those of hp48gx-hardware.md.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM, no part of its content (also no letter shapes), no emulator code, no logo. No source code of an emulator is opened.
- INV-2: each case names its source. An own choice is marked in hp48gx-hardware.md first, then tested.
- INV-3: no user interface, clock, or global state in the engine. The caller supplies the time.
- INV-4: no change of the app and of `Calcseum.Plugins`.
- INV-5: documents name no place to download a ROM, and say that the user needs the right to use the file.
- INV-6: the plugin only reads the ROM file. It sends and writes nothing.
- Tests with a ROM read `roms/gxrom-k`; without it, they are reported as skipped.

**Never:**
- No change of the other models. The Saturn library changes only by the method of Design Notes.
- Not here: exact speed, clock of the computer, kept memory (story 2); true look, computer keyboard, package (3); files (4); sound (5); cards (6); TypeScript (7).

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-01 | Model | The app starts | `HP 48GX` is in the menu, from `plugins/hp-48gx` | – |
| REQ-03 | Controllers | CONFIG, UNCNFG, RESET, C=ID for each; overlaps; both values of DA19 | The answers of section 1 | All configured: CONFIG has no effect, C=ID gives 0 |
| REQ-03 | Registers | Each register: write, read, state after a reset | Section 2; the CRC gives 538D and F577 for the two texts of 2.2 | – |
| REQ-03 | CRC | Instructions fetched, registers read, data read | Only the data counts | – |
| REQ-03 | Timers | Both with INT and WKE, one second | The event at the highest bit; 16 and 8192 steps | RUN = 0: both stand still |
| REQ-03 | Interrupts | Timer, key, ON; asleep and awake | Section 5 | – |
| REQ-04 | Picture | Own pictures with an offset, a line offset (also negative), a menu; DON = 0 | The expected pixels; dark | v = 0 or 1: no menu |
| REQ-04 | Annunciators | Each bit; AON or RUN clear | The sign; none | – |
| REQ-05 | Matrix | Each of the 49 keys alone, two at once | The bits of section 4.1 | – |
| REQ-05 | Short and quick | A press of 1 ms; ten digits quickly; the same digit twice | Each counts once, in order | A key that the switched-off program does not look at is dropped |
| REQ-06 | Start | Empty RAM, then NO | `Try To Recover Memory?`, `Memory Clear`, the empty stack | – |
| REQ-06 | Own test | ON-D, then C | `IROM OK` | – |
| REQ-06, REQ-29 | Calculation | C01 to C12, C14, C42, C43 of hp48gx-behaviour.md | The printed results, and the menu line where the case names one | – |
| REQ-08, REQ-09 | ROM file | Missing; wrong size; no text of a version; a changed byte; locked | The notice in the display; the engine line names this reason | No exception; the keys do nothing |
| REQ-09 | Engine line | Valid file | Names the file and its revision | – |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Saturn/ISaturnBus.cs` -- what the machine implements. `SaturnProcessor.Fetch()` in `SaturnProcessor.Instructions.cs:45` uses `Read`, like data, so the CRC cannot tell them apart yet
- `src/Calcseum.Saturn/SaturnProcessor.cs` -- `Step()`, `Time` in quarter cycles, `IsAsleep`, `IsInInterrupt`, `KeyInterruptState`; key logic and MP are already done there
- `src/Calcseum.Hp35/Emulator/Hp35Emulator.cs`, `Hp35RomFile.cs` -- pattern of `Press`/`Release`/`Advance`, and of `Read` with `Problem` texts that never throws
- `src/Calcseum.Hp35.Plugin/` -- pattern of csproj (`PluginFolder`), `Hp35Model`, `Hp35View` (ROM folder beside the library, `TimeProvider`, timer only while attached, at most 100 ms made up), `KeyPlace`, `CalculatorKey`
- `src/Calcseum.App/Calcseum.App.csproj` -- finds `*.Plugin` by a wildcard; no change needed
- `tests/Calcseum.App.Tests/StartTests.cs:33` -- list of all plugin files; needs the three new libraries
- `tests/Calcseum.Hp35.Tests/Hp35OriginalProgramTests.cs`, `SharedCases.cs`, `OwnProgram.cs` -- pattern for skipped ROM tests, the case reader, and a program of our own that the plugin tests link too
- `tests/Calcseum.Hp35.Plugin.Tests/WindowDriver.cs`, `EmulatorTests.cs` -- pattern of the plugin tests

## Tasks & Acceptance

**Execution:**
- [x] `_bmad-output/epic-hp-48gx/hp48gx-hardware.md` -- add the own choices of Design Notes -- INV-2
- [x] `src/Calcseum.Saturn/ISaturnBus.cs`, `SaturnProcessor.Instructions.cs` -- add `Fetch` -- CRC
- [x] `src/Calcseum.Hp48gx/` -- engine with the interface of Design Notes: memory and controllers, registers, timers, picture, key queue, ROM file -- agent A
- [x] `tests/Calcseum.Hp48gx.Tests/` -- all rows without a ROM, with `OwnRom.cs`: a file image of our own with the text and both checksums right -- agent A
- [x] `tests/cases/hp-48gx.json`, `tests/Calcseum.Hp48gx.Tests/` (`OriginalProgramTests.cs`, `DisplayReader.cs`) -- shared cases and all rows with a ROM -- agent B, from the documents, at the same time; runs them once A is done
- [x] `src/Calcseum.Hp48gx.Plugin/`, `tests/Calcseum.Hp48gx.Plugin.Tests/` -- plain drawing, 49 keys, display, notice, engine line, and their tests with `OwnRom.cs` -- agent C, at the same time
- [x] `Calcseum.slnx`, `tests/Calcseum.App.Tests/StartTests.cs` -- add the four projects and the plugin files
- [x] `README.md`, `BUILD.md` -- short: the model is in work, where its ROM file goes, the engine lines, the new projects, tests, and case file; remove "No model uses it yet" -- the full text comes with story 3

**Acceptance Criteria:**
- REQ-05: WHILE a mouse button or finger holds a key, the engine shall keep it down; WHEN the pointer is lost, the engine shall release it.
- REQ-06: WHEN the view appears, the plugin shall read the ROM file, also after it was added while the app runs.
- REQ-29: WHEN a case is lost from the case file or names no source, a test shall fail, also without a ROM.
- The 29 other cases of hp48gx-behaviour.md shall be run once, and Implementation Notes shall record which pass. Those that pass go into the case file.

## Implementation Notes

- 2026-12-27, before the agents: the four projects, `Fetch`, and the types of the interface are there; `Hp48gxEmulator` and `Hp48gxRomFile` still throw `NotImplementedException`. Agent A may add members, but changes no signature.
- `OwnRom.cs` (agent A writes it first): `internal static byte[] OwnRom.Create()` gives a valid file image with revision `Z`. Its program shows the key matrix live: the pixel (x, y) is dark while the key at IN bit x and OUT bit y is down, x 0 to 5, y 0 to 8; for ON it is the pixel (15, 9). The pixel (130, 63) is always dark and shows that the program runs. All else is light.
- Three agents work in one folder. Each builds and tests with an output of its own (`dotnet test <project> --artifacts-path <own temporary folder>`), changes only the files of its tasks, and commits nothing. `Calcseum.slnx` is done. `StartTests.cs`, `README.md`, and `BUILD.md` belong to agent C, `hp48gx-hardware.md` to agent A; A does not touch the files of B in the shared test project. The checks of all together run at the end, not in the agents.
- The first run with the ROM lost repeated digits (`1111111111` gave nine). Cause: 40 ms after a release is shorter than a step of TIMER1. It is 70 ms now, measured and recorded in hp48gx-hardware.md, 12.1.
- The 29 other cases: 27 pass and are in the case file. C24 shows `5.48036651488E-2`; the guide prints `.0548...`, so the value agrees and the notation does not. C37 gives the right result, but the menu is `ΔLIST ΣLIST ΠLIST SORT REVLI ADD`; revision K seems to differ from the guide. Both stay out of the file.
- C23 is compared rounded, as the guide prints it. The keyboard test of the calculator itself passes with all 49 keys (`KBD1 OK`).
- After NO, keys in the first 1.4 s are lost. A trace shows that the program takes each of them by its interrupt and then clears its buffer with the memory. README and 12.1 say so.
- ON during a calculation stops it and clears the keys that wait in the program.
- The tests with the ROM look for `roms` upwards from their output, so an `--artifacts-path` outside of the repository skips them.

## Plan Change Log

## Review Triage Log

Pass 1, 2026-12-27, lens quick: medium 0, low 2, false 1, maybe-false 0.

| Finding | Verdict | Route and evidence |
|---|---|---|
| Keys are lost while the program blocks interrupts, because the queue takes a leftover Served as seen; likely cause of the lost keys after NO | false | A trace after NO shows normal interrupts with ST bit 15 = 1 and RTI for each key; the program then clears its buffer. A queue that waits until IN is read gave the same results at 17 moments after NO and 40 moments of a calculation, so it was not kept. The behaviour is documented now |
| RUN = 0 does not stop the key scan, and this is not marked as own choice | low | patch: own choice added in 12.2, with the reason from 4.2 |
| 27 of the shared cases are protected only by their number | low | patch: the test names all 42 cases |

## Design Notes

**Interface between the agents**

```csharp
public enum Hp48gxKey { /* 49 names, for example A..F, Mth, Prg, Enter, LeftShift, Alpha, Digit0, On */ }
[Flags] public enum Hp48gxAnnunciators { None, LeftShift, RightShift, Alpha, Alert, Busy, Transmitting }  // powers of 2
public sealed class Hp48gxPicture {   // a copy, does not change
    public const int Width = 131, Height = 64;
    public bool this[int x, int y] { get; }  public Hp48gxAnnunciators Annunciators { get; }
}
public sealed class Hp48gxEmulator(Hp48gxRom rom) {   // starts with an empty RAM
    void Press(Hp48gxKey key);  void Release(Hp48gxKey key);  void Advance(TimeSpan elapsed);
    Hp48gxPicture ReadPicture();
}
public sealed record Hp48gxRomFile {   // as Hp35RomFile; Name = "rom/hp-48gx.rom"
    Hp48gxRom? Rom;  string? Problem;  bool IsValid;  static Read(string path);  static Parse(byte[] bytes);
}   // Hp48gxRom.Revision is the letter
```

**Saturn library:** `int Fetch(int address) => Read(address);` in `ISaturnBus`, a default method, so its tests stay as they are. `PC=(A)` and `PC=(C)` stay data (section 2.2).

**Time:** one emulated time drives processor, timers, and line counter. The processor gets 7,083,000 units a second (hp48gx-processor.md, Cycles), also with the display off, until story 2. Asleep, the machine jumps to the next timer event, key, or end of `Advance`.

**Key queue (own choice):** presses and releases take effect in their order. The next one waits
- after a press: until its interrupt was taken, or another key is already served, and then 30 ms;
- after a release: 70 ms (40 ms until the tests with the ROM, see Implementation Notes).

A press while the processor sleeps and OUT does not select the key is dropped with its release; otherwise it would block ON. ON is never dropped. Limit: the buffer of the original program holds only some keys, so more can be lost while it calculates.

**Engine lines:** `Emulator: rom/hp-48gx.rom, revision K`; otherwise `No program: ` and the reason, for example `no file rom/hp-48gx.rom`. The display shows `ROM FILE MISSING` and below it the name of the file, for an invalid file too.

**Reading the display in tests:** no document names the place of the fonts in the ROM. The test lets the program itself draw known characters, for example with `CHR` and `→GROB`, and compares the cells of the display with them. It keeps the shapes only in memory, and prints an unknown cell as `▯`.

**Drawing:** rectangles and system fonts, no font files, no logo; keys placed as in hp48gx-behaviour.md, section 1. Story 3 replaces it.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: no warning
- `dotnet test` for `tests/Calcseum.Hp48gx.Tests`, `tests/Calcseum.Hp48gx.Plugin.Tests`, `tests/Calcseum.Saturn.Tests`, `tests/Calcseum.App.Tests` -- expected: all pass, none skipped here
- once with `roms/gxrom-k` renamed: `dotnet test tests/Calcseum.Hp48gx.Tests` -- expected: ROM tests skipped, the others pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build` -- expected: pass, because a test reads `README.md`

**Manual checks (if no CLI):**
- `git status` and the diff show no ROM and no letter shapes.
- The user copies the ROM file to `rom/hp-48gx.rom` in the plugin folder, starts the app, presses NO, then `4.7 ENTER 2.1 yˣ`: `25.7872779682`. Without the file, the notice appears.
