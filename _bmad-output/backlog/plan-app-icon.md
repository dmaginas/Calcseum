---
title: 'Give the app an icon on all platforms'
type: feature
ticket: ''
created: '2026-12-23'
status: built
baseline_revision: 'a2fd19b5f9cc6ec9f286d4a6d6bc3eb3a20d1b98'
route: 'oneshot'
route_source: 'auto'
risk: 'low'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: []
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Problem:** The executable and the windows of Calcseum have no icon.

**Approach:** The picture that the user supplied (a black calculator on a transparent background) becomes the icon, and its transparency stays. Windows: embedded in the executable. All windows: icon in the taskbar, where the system shows one. Linux: `dotnet publish` adds the picture and what is needed for a desktop entry. macOS: `dotnet publish` creates `Calcseum.app` with the icon.

- Decision (user, 2026-12-23): all of this now, but no finished packages for Linux and macOS. macOS cannot be tested here.
- The picture comes from an icon collection. The user has not named it yet, so its licence is open.

**Success signal:** The packaged Calcseum.exe shows the icon with transparent areas in the Explorer.

</frozen-after-approval>

## Implementation Notes

- `Assets/calcseum.png` is the user's file, unchanged. `calcseum.ico` (nine sizes, 16 to 256) and `calcseum.icns` were made from it with Pillow.
- The picture is black, so on a dark taskbar it is hard to see. The user asked for it as it is.
- The bundle for macOS lies in the subfolder `bundle`: beside the executable `Calcseum.App`, a folder `Calcseum.app` cannot exist without upper and lower case.
- Programs that use GLib do not start an entry whose path contains %, so `add-to-menu.sh` refuses such a folder.
- Checked on Windows: the icon read from the packaged Calcseum.exe has a transparent corner.
- Checked on Linux in a container with a virtual screen: the entry is valid and starts the app, and the window has the icon and the class of the entry.
- `scripts/package.ps1` stops if the packaged executable does not have the icon.
- `dotnet build` failed twice with an error in AvaloniaBuildTasks (MSB4018, seen once in Calcseum.Hp35.Plugin, which this change does not touch) and passed when repeated, also in four full builds. A third failure on the same day named the reason: another process, not identified, used `obj/Debug/net10.0/Calcseum.Hp35.Plugin.dll` at that moment.
- Not checked: macOS (only the files of the bundle), and the look in a real taskbar.
- The user named the source after the build (2026-12-23): Flaticon, https://www.flaticon.com. Its pricing page asks free members for a link and the name of the author. The page with the terms refuses automated access, so they were not read.
- The icon is https://www.flaticon.com/free-icon/calculator_5649816. The user believes that its author is Magnific; the page itself could not be read, but Flaticon names Magnific for other icons.
- According to search results about the free licence of Flaticon (its own page was not read), apps and changes are allowed with the credit "designed by <author> from Flaticon", but not to sublicense the icon or to offer it for download.
- Replaced on 2026-12-23, as the user asked: `scripts/draw-icon.py` draws an own icon, a pocket calculator whose keys are the arches of an amphitheatre. Up to 24 pixels it has a simpler drawing. It has a dark outline and a light case, so it shows on light and dark taskbars. The picture of Flaticon, its notice, and its credit are gone from the files, and the notes above about `calcseum.png`, its black colour, and its licence are history.
- The commits with the picture of Flaticon were taken out of the history of Git on 2026-12-23, as the user asked: one commit replaces the four commits of the icon.

## Verification

- `dotnet build Calcseum.slnx` -- expected: no warnings
- `dotnet test Calcseum.slnx` -- expected: all tests pass
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: creates the zip file

## Review Triage Log

- medium, patched: a backslash in the folder got the wrong escape in `add-to-menu.sh`. Checked in the container with `\`, `"`, `$`, and a backtick in the path.
- medium, patched: the path of `chmod` for macOS in the README lacked `bundle/`.
- medium, patched: the bundle took every file of the publish folder, also a ROM. Now it takes only the published files; checked with a file `fake.rom` in the folder.
- low, partly patched: no tests for Linux and macOS. A test now compares the names in `Info.plist` with the program and the icon. The script and the bundle target have none, because the tests also run on Windows without a shell; they were checked by hand.
- low, patched: nothing checked the icon in the packaged executable. The package script does it now.
- medium, patched: the package did not say that the icon is not under the MIT licence. `licenses/Icon-NOTICE.txt` says it now.
