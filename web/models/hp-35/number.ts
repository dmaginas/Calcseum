/** The number of digits in the mantissa. */
export const digits = 10;

const maxExponent = 99;
const minMantissa = 1_000_000_000n;
const maxMantissa = 9_999_999_999n;

/**
 * A register value of the HP-35: a sign, a mantissa of 10 digits, and an exponent from -99 to 99.
 * Results are exact, then rounded to 10 digits with ties away from zero.
 */
export interface Hp35Number {
  /** The sign. A zero can be negative too: the display then shows `-0.` */
  readonly isNegative: boolean;

  /** Ten digits with the decimal point after the first one; 0 only for zero. */
  readonly mantissa: bigint;

  /** The power of ten of the first digit of the mantissa. */
  readonly exponent: number;
}

export const zero: Hp35Number = { isNegative: false, mantissa: 0n, exponent: 0 };

export function isZero(number: Hp35Number): boolean {
  return number.mantissa === 0n;
}

/** Creates `significand` × 10^`powerOfTen`, rounded and limited to the range. */
export function create(significand: bigint, powerOfTen: number): Hp35Number {
  return fromRatio(significand, 1n, powerOfTen);
}

export function negate(number: Hp35Number): Hp35Number {
  return { ...number, isNegative: !number.isNegative };
}

export function add(left: Hp35Number, right: Hp35Number): Hp35Number {
  // Zero has the exponent 0, so the difference is at most 198 and the exact sum stays small.
  const exponent = Math.min(left.exponent, right.exponent);
  const sum =
    getSignedMantissa(left) * powerOfTen(left.exponent - exponent) +
    getSignedMantissa(right) * powerOfTen(right.exponent - exponent);
  return create(sum, exponent - (digits - 1));
}

export function subtract(left: Hp35Number, right: Hp35Number): Hp35Number {
  return add(left, negate(right));
}

export function multiply(left: Hp35Number, right: Hp35Number): Hp35Number {
  return create(getSignedMantissa(left) * getSignedMantissa(right), left.exponent + right.exponent - 2 * (digits - 1));
}

/** Throws a RangeError if `right` is zero. */
export function divide(left: Hp35Number, right: Hp35Number): Hp35Number {
  if (isZero(right)) {
    throw new RangeError('Division by zero');
  }

  return fromRatio(getSignedMantissa(left), getSignedMantissa(right), left.exponent - right.exponent);
}

export function getSignedMantissa({ isNegative, mantissa }: Hp35Number): bigint {
  return isNegative ? -mantissa : mantissa;
}

export function powerOfTen(exponent: number): bigint {
  return 10n ** BigInt(exponent);
}

export function abs(value: bigint): bigint {
  return value < 0n ? -value : value;
}

export function countDigits(value: bigint): number {
  return abs(value).toString().length;
}

function fromRatio(numerator: bigint, denominator: bigint, power: number): Hp35Number {
  if (numerator === 0n) {
    return zero;
  }

  const isNegative = numerator < 0n !== denominator < 0n;
  numerator = abs(numerator);
  denominator = abs(denominator);

  // The quotient gets 10 or 11 digits before the decimal point; with 11, one step less is right.
  let shift = digits - (countDigits(numerator) - countDigits(denominator));
  let division = divideShifted(numerator, denominator, shift);
  if (division.quotient > maxMantissa) {
    shift--;
    division = divideShifted(numerator, denominator, shift);
  }

  let mantissa = division.quotient;
  let exponent = power - shift + (digits - 1);

  if (2n * division.remainder >= division.divisor) {
    mantissa++;
    if (mantissa > maxMantissa) {
      mantissa = minMantissa;
      exponent++;
    }
  }

  if (exponent > maxExponent) {
    return { isNegative, mantissa: maxMantissa, exponent: maxExponent };
  }

  return exponent < -maxExponent ? zero : { isNegative, mantissa, exponent };
}

function divideShifted(numerator: bigint, denominator: bigint, shift: number) {
  if (shift >= 0) {
    numerator *= powerOfTen(shift);
  } else {
    denominator *= powerOfTen(-shift);
  }

  return { quotient: numerator / denominator, remainder: numerator % denominator, divisor: denominator };
}
