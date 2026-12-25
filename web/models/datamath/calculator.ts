import type { DatamathKey, Operation } from './key';
import * as numbers from './number';
import type { DatamathNumber, Result } from './number';
import { NumberEntry } from './number-entry';

/** The sign, 8 digits, and the point. */
const displayLength = numbers.digits + 2;

/**
 * The Datamath II (TI-2500 II) without a user interface: it takes key presses and reports the display.
 * The behaviour and its sources are in `_bmad-output/epic-datamath-plugins/datamath-behaviour.md`.
 * It is a port of `src/Calcseum.Datamath`, and both pass `tests/cases/datamath.json`.
 */
export class DatamathCalculator {
  /** The last result or the last finished entry; the first number of a pending operation. */
  #number = numbers.zero;

  /** The number that the user is typing. CE leaves an empty one, which counts as zero. */
  #entry: NumberEntry | undefined;

  #operation: Operation | undefined;

  /** + and − use it when the second number is missing. */
  #lastEntered = numbers.zero;

  /** What = does with a number when no operation is pending. */
  #constant: { operation: Operation; number: DatamathNumber } | undefined;

  /** After % with +, −, or ×: the number to which = or an operation adds the percentage in the display. */
  #percentageBase: DatamathNumber | undefined;

  /** The decimal places that + and − show at least. */
  #places = 0;

  /** Only C and CE work until one of them removes the sign. */
  #isOverflow = false;

  /**
   * The 9 positions of the display, right-justified. The decimal point belongs to the digit before it, so the text
   * has 10 characters. Dark positions are spaces. An overflow has its sign in the first position: `C`, or `E` for a
   * negative number.
   */
  get display(): string {
    const isNegative = this.#number.units < 0n;
    const magnitude = numbers.formatMagnitude(this.#number);
    if (this.#isOverflow) {
      return (isNegative ? 'E' : 'C') + magnitude.padStart(displayLength - 1);
    }

    const text = this.#entry?.text ?? (isNegative ? '-' : '') + magnitude;
    return text.padStart(displayLength);
  }

  press(key: DatamathKey): void {
    if (this.#isOverflow && key !== 'C' && key !== 'CE') {
      return;
    }

    switch (key) {
      case '.':
        this.#openEntry().appendPoint();
        break;
      case '+':
      case '-':
      case '×':
      case '÷':
        if (key === '-' && !this.#entry && (this.#operation === '×' || this.#operation === '÷')) {
          this.#entry = new NumberEntry(true);
        } else {
          this.#startOperation(key);
        }

        break;
      case '%':
        this.#takePercent();
        break;
      case '=':
        this.#finish();
        break;
      case 'CE':
        this.#clearEntry();
        break;
      case 'C':
        this.#clear();
        break;
      default:
        this.#openEntry().appendDigit(Number(key));
    }
  }

  #openEntry(): NumberEntry {
    this.#percentageBase = undefined;
    return (this.#entry ??= new NumberEntry(false));
  }

  #startOperation(key: Operation): void {
    const pending = this.#operation;
    if (this.#percentageBase) {
      this.#completeTotal(this.#percentageBase);
    } else if (!pending) {
      this.#closeFirstEntry();
    } else if (this.#entry || (pending === key && (key === '+' || key === '-'))) {
      this.#calculate(pending, this.#takeSecondNumber(pending));
    }

    // Of two different operations in a row, the last one counts. Only + and − repeat.
    this.#operation = key;
  }

  #finish(): void {
    const pending = this.#operation;
    if (this.#percentageBase) {
      this.#completeTotal(this.#percentageBase);
    } else if (pending) {
      const second = this.#takeSecondNumber(pending);
      this.#constant = { operation: pending, number: pending === '×' ? this.#number : second };
      this.#calculate(pending, second);
    } else {
      this.#closeFirstEntry();
      if (this.#constant) {
        this.#calculate(this.#constant.operation, this.#constant.number);
      }
    }

    this.#operation = undefined;
  }

  #takePercent(): void {
    this.#percentageBase = undefined;
    const pending = this.#operation;
    if (!pending) {
      this.#closeFirstEntry();
      this.#showScaled(numbers.takePercent(this.#number, { units: 1n, places: 0 }));
      return;
    }

    const first = this.#number;
    const second = this.#takeSecondNumber(pending);
    this.#operation = undefined;
    if (pending === '÷') {
      this.#constant = { operation: pending, number: second };
      this.#showScaled(numbers.divideToPercent(first, second));
      return;
    }

    const percentage = numbers.takePercent(first, second);
    if (pending === '×') {
      this.#showScaled(percentage);
    } else {
      // A discount is a negative number, so the total is a sum in each case.
      this.#show(pending === '-' ? { ...percentage, number: numbers.negate(percentage.number) } : percentage);
    }

    // After the total, = adds the percentage again.
    this.#constant = { operation: '+', number: this.#number };
    this.#percentageBase = first;
  }

  #completeTotal(percentageBase: DatamathNumber): void {
    this.#percentageBase = undefined;
    this.#showSum(percentageBase, this.#number);
  }

  /** CE removes the sign of an overflow and keeps the number. Else it clears only a number under entry. */
  #clearEntry(): void {
    if (this.#isOverflow) {
      this.#isOverflow = false;
    } else if (this.#entry) {
      this.#entry = new NumberEntry(false);
    }
  }

  #clear(): void {
    this.#number = this.#lastEntered = numbers.zero;
    this.#entry = undefined;
    this.#operation = undefined;
    this.#constant = undefined;
    this.#percentageBase = undefined;
    this.#places = 0;
    this.#isOverflow = false;
  }

  /** An entry without an operation before it replaces the number in the display. */
  #closeFirstEntry(): void {
    if (this.#entry) {
      this.#number = this.#closeEntry(this.#entry);
    }
  }

  /** Without an entry, + and − take the last number entered, × and ÷ the number in the display. */
  #takeSecondNumber(operation: Operation): DatamathNumber {
    if (this.#entry) {
      return this.#closeEntry(this.#entry);
    }

    return operation === '+' || operation === '-' ? this.#lastEntered : this.#number;
  }

  #closeEntry(entry: NumberEntry): DatamathNumber {
    this.#entry = undefined;
    this.#lastEntered = entry.value;
    return this.#lastEntered;
  }

  #calculate(operation: Operation, second: DatamathNumber): void {
    switch (operation) {
      case '+':
        this.#showSum(this.#number, second);
        break;
      case '-':
        this.#showSum(this.#number, numbers.negate(second));
        break;
      case '×':
        this.#showScaled(numbers.multiply(this.#number, second));
        break;
      case '÷':
        this.#showScaled(numbers.divide(this.#number, second));
        break;
    }
  }

  #showSum(left: DatamathNumber, right: DatamathNumber): void {
    this.#places = Math.max(this.#places, left.places, right.places);
    this.#show(numbers.add(left, right, this.#places));
  }

  /** A result of × or ÷ sets the decimal places anew; only a zero leaves them. */
  #showScaled(result: Result): void {
    if (result.number.units !== 0n) {
      this.#places = result.number.places;
    }

    this.#show(result);
  }

  #show(result: Result): void {
    this.#number = result.number;
    this.#isOverflow = result.isOverflow;
  }
}
