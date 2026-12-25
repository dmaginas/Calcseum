import { type DatamathNumber, digits, formatMagnitude, negate, zero } from './number';

/** A number under entry. It is negative after × or ÷ and −, and then shows `-0.` before its first digit. */
export class NumberEntry {
  readonly #isNegative: boolean;
  #magnitude = zero;
  #hasPoint = false;

  constructor(isNegative: boolean) {
    this.#isNegative = isNegative;
  }

  get value(): DatamathNumber {
    return this.#isNegative ? negate(this.#magnitude) : this.#magnitude;
  }

  get text(): string {
    return (this.#isNegative ? '-' : '') + formatMagnitude(this.#magnitude);
  }

  appendDigit(digit: number): void {
    const isFull = formatMagnitude(this.#magnitude).length > digits; // The point is not a digit.
    if (!isFull) {
      this.#magnitude = {
        units: this.#magnitude.units * 10n + BigInt(digit),
        places: this.#hasPoint ? this.#magnitude.places + 1 : 0,
      };
    }
  }

  appendPoint(): void {
    this.#hasPoint = true;
  }
}
