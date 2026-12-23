# Walkthrough: the HP-35 engine and its first window

Target: commit 9e4c0a5 · Ended by the user after block 2; blocks 3 to 9 were not reviewed

- [x] 1 Intent
- [ ] 2 Broad strokes (shown, not accepted separately)
- [ ] 3 Keys and stack
- [ ] 4 Number entry
- [ ] 5 Exact arithmetic
- [ ] 6 Display text
- [ ] 7 Window and blinking
- [ ] 8 Tests and their sources
- [ ] 9 Periphery

## 1 Intent

> The user enters numbers in a first simple window and calculates with the stack, and the display reads like the original; R↓, x⇄y, CLx, and CLR work too. This story also creates the solution and the test project.

Source: the description of [story 1](../tickets/story-users-calculate-with-the-four-basic-operations.md). The details of the original are in [hp35-behaviour.md](../hp35-behaviour.md).

## 2 Broad strokes

A window sends each click as a key to an engine and shows the 15 characters that the engine returns. The engine knows neither the window nor the time.

- [MainWindow.axaml.cs:83](../../../src/Calcseum.App/MainWindow.axaml.cs#L83) passes a click to the engine
- [Hp35Calculator.cs:34](../../../src/Calcseum.Hp35/Hp35Calculator.cs#L34) is the only way in: one method for all keys
- [NumberEntry.cs:63](../../../src/Calcseum.Hp35/NumberEntry.cs#L63) builds the number while the user types
- [Hp35Number.cs:69](../../../src/Calcseum.Hp35/Hp35Number.cs#L69) rounds every exact result to 10 digits
- [Hp35DisplayFormat.cs:12](../../../src/Calcseum.Hp35/Hp35DisplayFormat.cs#L12) turns a number into the display text

## 3 Keys and stack

Four registers hold X, Y, Z, and T. Keys that type a number return early; all others first close the entry. One flag decides whether the next number pushes X up or replaces it.

- [Hp35Calculator.cs:18](../../../src/Calcseum.Hp35/Hp35Calculator.cs#L18): the lift flag; ENTER, CLx, CLR, and an error clear it
- [Hp35Calculator.cs:97](../../../src/Calcseum.Hp35/Hp35Calculator.cs#L97): the start of a new number, with the lift
- [Hp35Calculator.cs:115](../../../src/Calcseum.Hp35/Hp35Calculator.cs#L115): CHS outside an entry makes the next number negative
- [Hp35Calculator.cs:143](../../../src/Calcseum.Hp35/Hp35Calculator.cs#L143): the drop of the stack; no result means an error

## 4 Number entry

The typed characters are kept as text, because the display shows `9.10` and `005.` as typed. The value is calculated from the text.

- [NumberEntry.cs:63](../../../src/Calcseum.Hp35/NumberEntry.cs#L63): ten digits at most; a third exponent digit pushes out the first
- [NumberEntry.cs:89](../../../src/Calcseum.Hp35/NumberEntry.cs#L89): EEX, with the added 1 when the number is zero so far
- [NumberEntry.cs:38](../../../src/Calcseum.Hp35/NumberEntry.cs#L38): the range check that ends an entry at once

## 5 Exact arithmetic

A number is a sign, ten digits, and an exponent. Each operation builds the exact result from whole numbers of any size and rounds once, ties away from zero.

- [Hp35Number.cs:47](../../../src/Calcseum.Hp35/Hp35Number.cs#L47): addition on a common exponent
- [Hp35Number.cs:69](../../../src/Calcseum.Hp35/Hp35Number.cs#L69): the one place that rounds and limits the range

## 6 Display text

Results from 10^-2 up to 10^10 show without an exponent, all others with one.

- [Hp35DisplayFormat.cs:20](../../../src/Calcseum.Hp35/Hp35DisplayFormat.cs#L20): the choice of the form
- [Hp35DisplayFormat.cs:28](../../../src/Calcseum.Hp35/Hp35DisplayFormat.cs#L28): the cut last digit between 0.01 and 0.1

## 7 Window and blinking

A table lists 22 keys with their places on the original. One timer handles the short dark phase after each key and the blinking.

- [MainWindow.axaml.cs:21](../../../src/Calcseum.App/MainWindow.axaml.cs#L21): the table of keys
- [MainWindow.axaml.cs:90](../../../src/Calcseum.App/MainWindow.axaml.cs#L90): the change between lit and dark

## 8 Tests and their sources

Each row has a source, the keys, and the expected displays, so it can be compared with the manual directly.

- [Hp35CalculatorTests.cs:109](../../../tests/Calcseum.Hp35.Tests/Hp35CalculatorTests.cs#L109): the examples of the manual
- [Hp35CalculatorTests.cs:82](../../../tests/Calcseum.Hp35.Tests/Hp35CalculatorTests.cs#L82): stack and lift
- [MainWindowTests.cs:61](../../../tests/Calcseum.App.Tests/MainWindowTests.cs#L61): each button against the engine
- [MainWindowTests.cs:83](../../../tests/Calcseum.App.Tests/MainWindowTests.cs#L83): blinking with real time

## 9 Periphery

- [Directory.Build.props](../../../Directory.Build.props): warnings count as errors in all projects
- [Calcseum.slnx](../../../Calcseum.slnx): the four projects
- [README.md](../../../README.md): how to build, test, and run
- [CLAUDE.md](../../../CLAUDE.md): the new rule for unit tests
- [.gitignore](../../../.gitignore): build output
