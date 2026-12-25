import { compose } from './display-format';
import { create, digits, type Hp35Number, isZero, negate } from './number';

/** A number under entry, exactly as the user typed it. */
export class NumberEntry {
  #mantissa = '';
  #isNegative: boolean;
  #hasExponent = false;
  #isExponentNegative = false;
  #exponent = 0;

  constructor(isNegative: boolean) {
    this.#isNegative = isNegative;
  }

  get value(): Hp35Number {
    const [whole = '', places = ''] = this.#mantissa.split('.');
    const significand = BigInt(whole + places); // An empty text gives 0.
    const value = create(significand, this.#signedExponent - places.length);

    // The sign counts for a zero that was typed, but not for a number that fell below the range.
    return this.#isNegative && (significand === 0n || !isZero(value)) ? negate(value) : value;
  }

  get display(): string {
    return compose(
      this.#isNegative,
      this.#hasPoint ? this.#mantissa : `${this.#mantissa}.`,
      this.#hasExponent ? { isNegative: this.#isExponentNegative, magnitude: this.#exponent } : undefined,
    );
  }

  /** The value left the range of the calculator, which ends the entry. */
  get isOutOfRange(): boolean {
    const firstDigitIndex = this.#mantissa.search(/[1-9]/);
    if (firstDigitIndex < 0) {
      return false;
    }

    // Without the exponent every entry is inside the range, so the exponent of the first digit decides.
    const pointIndex = this.#hasPoint ? this.#mantissa.indexOf('.') : this.#mantissa.length;
    const magnitude = firstDigitIndex < pointIndex ? pointIndex - firstDigitIndex - 1 : pointIndex - firstDigitIndex;
    return Math.abs(magnitude + this.#signedExponent) > 99;
  }

  get #signedExponent(): number {
    return this.#isExponentNegative ? -this.#exponent : this.#exponent;
  }

  get #hasPoint(): boolean {
    return this.#mantissa.includes('.');
  }

  get #isFull(): boolean {
    return this.#mantissa.replace('.', '').length >= digits;
  }

  appendDigit(digit: number): void {
    if (this.#hasExponent) {
      // A third digit pushes out the first.
      this.#exponent = (this.#exponent * 10 + digit) % 100;
    } else if (!this.#isFull) {
      this.#mantissa += digit;
    }
  }

  appendPoint(): void {
    if (this.#hasExponent) {
      this.#exponent = 0;
      this.#isExponentNegative = false;
    } else if (!this.#hasPoint) {
      this.#mantissa += '.';
    }
  }

  startExponent(): void {
    if (this.#hasExponent) {
      return;
    }

    if (!/[1-9]/.test(this.#mantissa)) {
      if (this.#isFull) {
        return;
      }

      this.#mantissa += '1';
    }

    this.#hasExponent = true;
  }

  /** CHS while the entry is open: it changes the part that the user is typing. */
  changeSign(): void {
    if (this.#hasExponent) {
      this.#isExponentNegative = !this.#isExponentNegative;
    } else {
      this.changeNumberSign();
    }
  }

  /** CHS after ENTER: it changes the sign of the whole number. */
  changeNumberSign(): void {
    this.#isNegative = !this.#isNegative;
  }
}
