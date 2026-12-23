---
id: 2
type: story
title: "Authors write a calculator outside of the repository"
parent: epic-publication-readiness
covers: [REQ-10, REQ-11, REQ-12, REQ-13, REQ-14, REQ-15, REQ-24, REQ-25]
invariants: [INV-1, INV-3]
context: [_bmad-output/forge-calculator-models/forge-calculator-models.md]
after: [1]
refined: true
hitl: false
risk: medium
---

# Authors write a calculator outside of the repository

## Description

The package brings the plugin interface, and a guide leads an author from an empty folder to a calculator that appears in the menu of the packaged app. Nothing in the repository has to change for it.

## Requirements

- **REQ-10 — Interface in the package:** The zip file shall contain `Calcseum.Plugins.dll` with its XML documentation in the folder `plugin-interface`.
- **REQ-10 — Script stops:** IF one of these two files is missing in the zip file, THEN the package script shall stop with an error.
- **REQ-10 — Not loaded:** The app shall show the same models with and without the folder `plugin-interface`.
- **REQ-10 — Members documented:** The XML documentation shall describe each public type and each public member of the interface.
- **REQ-11 — From nothing to the menu:** WHEN an author follows the guide in an empty folder, the packaged app shall show the new calculator in its menu.
- **REQ-12 — Members explained:** The guide shall say for each member of the interface when the app uses it and what it expects.
- **REQ-12 — Names explained:** The guide shall state the rules for the name of the library, its subfolder of `plugins`, and the model.
- **REQ-12 — Versions named:** The guide shall name the versions of .NET and Avalonia that the packaged app uses.
- **REQ-13 — Complete example:** The guide shall contain each file of an example that calculates with the four basic operations by mouse and computer keyboard.
- **REQ-13 — Neutral design:** The example shall use a name and a drawing that imitate no real calculator.
- **REQ-14 — Skipped plugins:** The guide shall list each fault that makes the app skip a plugin without a message.
- **REQ-14 — Ended app:** The guide shall list the members whose exceptions end the app.
- **REQ-14 — Finding faults:** The guide shall give a way to see the cause of both kinds of faults, without a change to the app.
- **REQ-15 — Own responsibility:** The guide shall state that plugins of others live outside of this repository, and that their authors answer for names, designs, and ROMs.
- **REQ-15 — Trust:** The guide shall state that a plugin runs with the rights of the app.
- **REQ-24 — Libraries left out:** The guide shall name the libraries that the app supplies and show how the project leaves them out.
- **REQ-25 — PDF in the package:** The zip file shall contain the guide as a PDF file in `plugin-interface`, beside the Markdown file.
- **REQ-25 — One source:** The package script shall make the PDF file from the Markdown file at each run.
- **REQ-25 — Whole text:** The PDF file shall show the whole guide, with no line of code cut off at the edge of a page.
- **REQ-25 — PDF fails:** IF the PDF file cannot be made, THEN the package script shall stop with an error.

## Invariants & Boundaries

- Binding invariants: `INV-1` (private until declared), `INV-3` (neutral app)
- Must not change: the members of the plugin interface, the way the app finds and skips plugins, and the four models.
- Not part: a package on nuget.org, a template for `dotnet new`, a message in the app for a skipped plugin, and `CONTRIBUTING.md` (story 3).

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-10 | `scripts/package.ps1` | The zip file holds both files in `plugin-interface` | Package script |
| REQ-10 | One of the two files is missing | The script stops with an error | Negative run of the script |
| REQ-10 | Unpacked app with and without the folder | The same models | Run of the packaged app |
| REQ-10 | A public member without documentation | The build fails | Build |
| REQ-11, REQ-13, REQ-24 | The files of the guide, written into an empty temporary folder and built | The build succeeds, and its output holds no library that the app supplies | Automated test that reads the files from the guide |
| REQ-11, REQ-13 | The built example in a subfolder of `plugins` | The app loads it, and `12 + 3 =` shows 15 by mouse and by keyboard | Automated test |
| REQ-13 | Division by zero in the example | The example shows an error, and the app keeps running | Automated test |
| REQ-12 | Each public member of the interface | Its name is in the guide | Automated test |
| REQ-12 | Versions of .NET and Avalonia in the project of the app | The guide names the same ones | Automated test |
| REQ-14 | Each listed fault | The app skips the plugin, or ends, as the guide says | Automated test; run of the packaged app for the faults that end it |
| REQ-14 | The described way of finding a fault | It shows the cause | Run of the steps |
| REQ-25 | `scripts/package.ps1` | The zip file holds the PDF file, and its text has each heading and the source of the example | Package script; comparison of the text |
| REQ-25 | Pages of the PDF file | Tables and code are readable, nothing is cut off | Look at each page |
| REQ-25 | The tool for the PDF file is missing | The script stops with an error | Negative run of the script |
| REQ-15 | Guide | The statements on the place, the responsibility, and the rights are there | Review |

Verify: In an empty folder outside of the repository, somebody who has only the zip file and the guide builds the example, copies it into `plugins`, and calculates with it in the unpacked app.

## References

- parent — _bmad-output/epic-publication-readiness/epic-publication-readiness.md, section Requirements
- idea — _bmad-output/forge-calculator-models/forge-calculator-models.md, sections Locked and Weak points
- Avalonia documentation — https://docs.avaloniaui.net/

## Notes

- Decision: 2026-12-24, The guide is `docs/plugin-guide.md`, and the README links to it.
- Decision: 2026-12-24, The package also contains the guide, in `plugin-interface`, so that an author needs only the zip file.
- Decision: 2026-12-24, The example is called "Example", has digits, point, the four basic operations, equals, and C, and shows an error for a division by zero.
- Decision: 2026-12-24, The tests take the source of the example from the guide itself, so the guide cannot become outdated unnoticed. The test needs the .NET SDK and the NuGet package of Avalonia, which the build of the app already needs.
- Decision: 2026-12-24, The guide describes Windows, the only system with a package. It names Linux and macOS as not tried with a package.
- Decision: 2026-12-24, The guide is also made as a PDF file; the Markdown file stays the only source.
- Assumption: The PDF file is only in the package and not in Git, because it can be made again at any time.
- Checked on 2026-12-24 with a throwaway plugin: a library that was built outside of the repository, only with `Calcseum.Plugins.dll` and Avalonia 12.2.2, runs in the packaged app. An exception in `CreateView` ends the app and appears in its error output.
