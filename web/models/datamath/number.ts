/** The zero before the point is one of the digits. */
export const digits = 8;

const mostPlaces = digits - 1;

/** A number of at most 8 digits: a whole count of units and its decimal places, so 1.070 and 1.07 differ. */
export interface DatamathNumber {
  readonly units: bigint;
  readonly places: number;
}

/** A number that is ready for the display. Overflow also stands for a division by zero. */
export interface Result {
  readonly number: DatamathNumber;
  readonly isOverflow: boolean;
}

export const zero: DatamathNumber = { units: 0n, places: 0 };

/** The number without its sign, always with a point: `5.` or `0.05`. */
export function formatMagnitude({ units, places }: DatamathNumber): string {
  const text = abs(units).toString().padStart(places + 1, '0');
  const point = text.length - places;
  return `${text.slice(0, point)}.${text.slice(point)}`;
}

export function negate({ units, places }: DatamathNumber): DatamathNumber {
  return { units: -units, places };
}

/** Adds with the given decimal places, at least as many as both numbers have, and keeps the zeros at the end. */
export function add(left: DatamathNumber, right: DatamathNumber, places: number): Result {
  const sum = left.units * powerOfTen(places - left.places) + right.units * powerOfTen(places - right.places);
  return cut(sum, powerOfTen(places), places);
}

export function multiply(left: DatamathNumber, right: DatamathNumber): Result {
  return cutAndTrim(left.units * right.units, powerOfTen(left.places + right.places));
}

export function divide(left: DatamathNumber, right: DatamathNumber): Result {
  return divideWithFactor(left, right, 1n);
}

/** The given percentage of a number. */
export function takePercent(number: DatamathNumber, percentage: DatamathNumber): Result {
  return cutAndTrim(number.units * percentage.units, powerOfTen(number.places + percentage.places + 2));
}

/** How many percent of `right` the number `left` is. */
export function divideToPercent(left: DatamathNumber, right: DatamathNumber): Result {
  return divideWithFactor(left, right, 100n);
}

function divideWithFactor(left: DatamathNumber, right: DatamathNumber, factor: bigint): Result {
  if (right.units === 0n) {
    return { number: zero, isOverflow: true };
  }

  const sign = right.units < 0n ? -1n : 1n;
  const numerator = left.units * powerOfTen(right.places) * factor * sign;
  return cutAndTrim(numerator, abs(right.units) * powerOfTen(left.places));
}

function cutAndTrim(numerator: bigint, denominator: bigint): Result {
  const result = cut(numerator, denominator, mostPlaces);
  if (result.isOverflow) {
    return result;
  }

  let { units, places } = result.number;
  while (places > 0 && units % 10n === 0n) {
    units /= 10n;
    places--;
  }

  return { number: { units, places }, isOverflow: false };
}

/**
 * Cuts an exact fraction to 8 digits, without rounding. A number that is too large keeps its first 8 digits,
 * with the point 8 places too far left. The division of BigInt cuts toward zero.
 */
function cut(numerator: bigint, denominator: bigint, places: number): Result {
  const whole = numerator / denominator;
  const wholeDigits = abs(whole).toString().length;
  if (wholeDigits > digits) {
    const units = whole / powerOfTen(wholeDigits - digits);

    // Only a percentage of a division can have more than 16 digits; it then has no places.
    return { number: { units, places: Math.max(0, 2 * digits - wholeDigits) }, isOverflow: true };
  }

  const kept = Math.min(places, digits - wholeDigits);
  return { number: { units: (numerator * powerOfTen(kept)) / denominator, places: kept }, isOverflow: false };
}

function powerOfTen(exponent: number): bigint {
  return 10n ** BigInt(exponent);
}

function abs(value: bigint): bigint {
  return value < 0n ? -value : value;
}
