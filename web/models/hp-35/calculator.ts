import { format } from './display-format';
import * as functions from './functions';
import type { Hp35Key } from './key';
import * as numbers from './number';
import type { Hp35Number } from './number';
import { NumberEntry } from './number-entry';

/**
 * The HP-35 without a user interface: it takes key presses and reports the display.
 * The behaviour and its sources are in `_bmad-output/epic-hp35-simulator/hp35-behaviour.md`.
 * It is a port of the simulator in `src/Calcseum.Hp35`, and both pass `tests/cases/hp-35.json`.
 */
export class Hp35Calculator {
  #x = numbers.zero;
  #y = numbers.zero;
  #z = numbers.zero;
  #t = numbers.zero;
  #memory = numbers.zero;

  /** The typed form of X. ENTER and STO close the entry but keep the form visible. */
  #entry: NumberEntry | undefined;
  #isEntryOpen = false;

  /** The next number pushes X to Y instead of replacing it. */
  #liftsStack = false;

  /**
   * The last key was CHS outside an entry. A number that follows directly is negative, and the old X goes to Y with
   * its sign before that CHS, so after CHS twice with the opposite sign.
   */
  #changedSign = false;

  /** The last key was arc: sin, cos, or tan is the inverse function. */
  #isArc = false;

  #isBlinking = false;

  /**
   * The 15 positions of the display: sign, 11 for the digits and the decimal point, exponent sign, 2 exponent digits.
   * Dark positions are spaces.
   */
  get display(): string {
    return this.#entry?.display ?? format(this.#x);
  }

  /** The last operation was improper: the display blinks until the next key press. */
  get isBlinking(): boolean {
    return this.#isBlinking;
  }

  press(key: Hp35Key): void {
    this.#isBlinking = false;

    // arc changes nothing else, so an open entry goes on after it.
    const isArc = this.#isArc;
    this.#isArc = key === 'arc';
    if (key === 'arc') {
      return;
    }

    switch (key) {
      case '.':
        this.#type((entry) => entry.appendPoint());
        return;
      case 'EEX':
        this.#type((entry) => entry.startExponent());
        return;
      case 'CHS':
        this.#changeSign();
        return;
      case '0': case '1': case '2': case '3': case '4': case '5': case '6': case '7': case '8': case '9':
        this.#type((entry) => entry.appendDigit(Number(key)));
        return;
    }

    this.#isEntryOpen = false;
    this.#changedSign = false;
    const x = this.#x;
    const y = this.#y;

    switch (key) {
      case '↑':
        this.#pushX(x);
        this.#liftsStack = false;
        break;
      case 'CLx':
        this.#setX(numbers.zero, false);
        break;
      case 'CLR':
        this.#y = this.#z = this.#t = this.#memory = numbers.zero;
        this.#setX(numbers.zero, false);
        break;
      case 'R↓':
        this.#setX(y, true);
        [this.#y, this.#z, this.#t] = [this.#z, this.#t, x];
        break;
      case 'x⇄y':
        this.#y = x;
        this.#setX(y, true);
        break;
      case '+':
        this.#calculate(numbers.add(y, x));
        break;
      case '−':
        this.#calculate(numbers.subtract(y, x));
        break;
      case '×':
        this.#calculate(numbers.multiply(y, x));
        break;
      case '÷':
        this.#calculate(numbers.isZero(x) ? undefined : numbers.divide(y, x));
        break;
      case 'x^y':
        this.#raiseToPower();
        break;
      case 'log':
        this.#setResult(functions.commonLogarithm(x));
        break;
      case 'ln':
        this.#setResult(functions.naturalLogarithm(x));
        break;
      case 'e^x':
        this.#setResult(functions.exponential(x));
        break;
      case '√x':
        this.#setResult(functions.squareRoot(x));
        break;
      case '1/x':
        this.#setResult(functions.reciprocal(x));
        break;
      case 'sin':
        this.#calculateAngle(isArc ? functions.arcSine(x) : functions.sine(x));
        break;
      case 'cos':
        this.#calculateAngle(isArc ? functions.arcCosine(x) : functions.cosine(x));
        break;
      case 'tan':
        this.#calculateAngle(isArc ? functions.arcTangent(x) : functions.tangent(x));
        break;
      case 'STO':
        this.#memory = x;
        this.#liftsStack = false;
        break;
      case 'RCL':
        this.#enterNumber(this.#memory);
        break;
      case 'π':
        this.#enterNumber(functions.pi);
        break;
      default:
        key satisfies never;
    }
  }

  #type(edit: (entry: NumberEntry) => void): void {
    if (!this.#isEntryOpen || !this.#entry) {
      if (this.#liftsStack) {
        this.#pushX(this.#changedSign ? numbers.negate(this.#x) : this.#x);
      }

      this.#entry = new NumberEntry(this.#changedSign);
      this.#isEntryOpen = true;
      this.#changedSign = false;

      // For π and RCL, which lift the finished number.
      this.#liftsStack = true;
    }

    edit(this.#entry);
    this.#takeEntry(this.#entry);
  }

  #changeSign(): void {
    if (this.#isEntryOpen && this.#entry) {
      this.#entry.changeSign();
      this.#takeEntry(this.#entry);
      return;
    }

    this.#changedSign = true;
    this.#x = numbers.negate(this.#x);
    this.#entry?.changeNumberSign();
  }

  #takeEntry(entry: NumberEntry): void {
    if (entry.isOutOfRange) {
      this.#isEntryOpen = false;
      this.#setX(entry.value, false);
    } else {
      this.#x = entry.value;
    }
  }

  /** Drops the stack and stores the result; no result means an improper operation. */
  #calculate(result: Hp35Number | undefined): void {
    this.#dropStack();
    this.#setResult(result);
  }

  /** x^y drops the stack too, but not when it is improper. */
  #raiseToPower(): void {
    const result = functions.power(this.#x, this.#y);
    if (result) {
      this.#dropStack();
    }

    this.#setResult(result);
  }

  /** sin, cos, tan, and their arc versions copy z to T. An improper x moves to Y instead. */
  #calculateAngle(result: Hp35Number | undefined): void {
    if (result) {
      this.#t = this.#z;
    } else {
      this.#pushX(this.#x);
    }

    this.#setResult(result);
  }

  /** Stores the result in X; no result means an improper operation. */
  #setResult(result: Hp35Number | undefined): void {
    this.#setX(result ?? numbers.zero, result !== undefined);
    this.#isBlinking = result === undefined;
  }

  /** π and RCL enter a whole number at once. */
  #enterNumber(value: Hp35Number): void {
    if (this.#liftsStack) {
      this.#pushX(this.#x);
    }

    this.#setX(value, true);
  }

  #setX(value: Hp35Number, liftsStack: boolean): void {
    this.#x = value;
    this.#entry = undefined;
    this.#liftsStack = liftsStack;
  }

  #pushX(value: Hp35Number): void {
    [this.#y, this.#z, this.#t] = [value, this.#y, this.#z];
  }

  /** t stays in T. */
  #dropStack(): void {
    [this.#y, this.#z] = [this.#z, this.#t];
  }
}
