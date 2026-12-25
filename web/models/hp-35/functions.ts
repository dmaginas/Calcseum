import {
  abs, countDigits, create, digits, divide, getSignedMantissa, type Hp35Number, isZero, powerOfTen, zero,
} from './number';

/**
 * The function keys as exact mathematics, rounded to 10 digits. Angles are in degrees.
 * A function returns undefined when its argument is improper. A negative zero is improper wherever a negative
 * number is.
 */

/** Decimal places of the fixed-point numbers. The smallest result, 10^-99, still has about 60 correct digits. */
const places = 160;

/**
 * Results are first rounded to this many digits. This removes the tiny error of the series,
 * so that exact results stay exact and ties are recognized as ties.
 */
const workingDigits = 50;

const one = powerOfTen(places);

/** e to this power is far outside the range of the calculator, in both directions. */
const exponentLimit = 1000n * one;

/** A power of ten that `create` limits to the largest number. */
const overflowPower = 100;

/** 3 ln 2 + ln 1.25 */
const ln10 = 6n * inverseHyperbolicTangent(one / 3n) + 2n * inverseHyperbolicTangent(one / 9n);

/** The formula of Machin */
const fixedPi = 16n * arcTangentSeries(one / 5n) - 4n * arcTangentSeries(one / 239n);

/** The number that the key π enters. */
export const pi = round(fixedPi);

export function reciprocal(x: Hp35Number): Hp35Number | undefined {
  return isZero(x) ? undefined : divide(create(1n, 0), x);
}

export function squareRoot(x: Hp35Number): Hp35Number | undefined {
  return x.isNegative ? undefined : round(integerSquareRoot(toFixed(x) * one));
}

export function naturalLogarithm(x: Hp35Number): Hp35Number | undefined {
  return isPositive(x) ? round(ln(x)) : undefined;
}

export function commonLogarithm(x: Hp35Number): Hp35Number | undefined {
  return isPositive(x) ? round((ln(x) * one) / ln10) : undefined;
}

export function exponential(x: Hp35Number): Hp35Number {
  return exp(toFixed(x));
}

/** x to the power of y. */
export function power(x: Hp35Number, y: Hp35Number): Hp35Number | undefined {
  return isPositive(x) ? exp((ln(x) * toFixed(y)) / one) : undefined;
}

export function sine(x: Hp35Number): Hp35Number {
  return round(calculateSineAndCosine(x).sine);
}

export function cosine(x: Hp35Number): Hp35Number {
  return round(calculateSineAndCosine(x).cosine);
}

/** At 90° and the like the tangent overflows with the sign of the sine. */
export function tangent(x: Hp35Number): Hp35Number {
  const { sine, cosine } = calculateSineAndCosine(x);
  return cosine === 0n ? create(sine < 0n ? -1n : 1n, overflowPower) : round((sine * one) / cosine);
}

export function arcSine(x: Hp35Number): Hp35Number | undefined {
  const sine = toFixed(x);
  return abs(sine) <= one ? round(arcSineDegrees(sine)) : undefined;
}

export function arcCosine(x: Hp35Number): Hp35Number | undefined {
  const cosine = toFixed(x);
  return abs(cosine) <= one ? round(90n * one - arcSineDegrees(cosine)) : undefined;
}

export function arcTangent(x: Hp35Number): Hp35Number {
  return round(arcTangentDegrees(toFixed(x), one));
}

function isPositive(x: Hp35Number): boolean {
  return !x.isNegative && !isZero(x);
}

/** Exact, because the last digit of the smallest number is at 10^-108. */
function toFixed(x: Hp35Number): bigint {
  return getSignedMantissa(x) * powerOfTen(places + x.exponent - (digits - 1));
}

/** Rounds `value` × 10^`power` to the working digits, then to 10. */
function round(value: bigint, power = 0): Hp35Number {
  const surplus = countDigits(value) - workingDigits;
  if (surplus > 0) {
    const unit = powerOfTen(surplus);
    const half = unit / 2n;
    value = (value + (value < 0n ? -half : half)) / unit;
    power += surplus;
  }

  return create(value, power - places);
}

function ln(x: Hp35Number): bigint {
  // x = mantissa × 10^exponent. The mantissa from 0.3 to 3 keeps the series short,
  // and an x just below 1 keeps its digits.
  let unit = powerOfTen(digits - 1);
  let { mantissa, exponent } = x;
  if (mantissa > 3n * unit) {
    unit *= 10n;
    exponent++;
  }

  return 2n * inverseHyperbolicTangent(((mantissa - unit) * one) / (mantissa + unit)) + BigInt(exponent) * ln10;
}

function exp(x: bigint): Hp35Number {
  // Without this limit an exponent such as 10^99 would need as many digits.
  if (abs(x) > exponentLimit) {
    return x > 0n ? create(1n, overflowPower) : zero;
  }

  // e^x = e^rest × 10^power, so that small results keep their digits.
  const power = x / ln10;
  const rest = x - power * ln10;
  let sum = one;
  let term = one;
  for (let n = 1n; term !== 0n; n++) {
    term = (term * rest) / one / n;
    sum += term;
  }

  return round(sum, Number(power));
}

function calculateSineAndCosine(x: Hp35Number): { sine: bigint; cosine: bigint } {
  // Exact in degrees, so that the sine of 180° and the cosine of 90° are exactly zero.
  const angle = abs(toFixed(x)) % (360n * one);
  const quadrant = Number(angle / (90n * one));
  const rest = angle % (90n * one);

  const isAbove45 = rest > 45n * one;
  const radians = ((isAbove45 ? 90n * one - rest : rest) * fixedPi) / (180n * one);
  let sine = alternatingSeries(radians, radians, 1n);
  let cosine = alternatingSeries(one, radians, 0n);
  if (isAbove45) {
    [sine, cosine] = [cosine, sine];
  }

  for (let i = 0; i < quadrant; i++) {
    [sine, cosine] = [cosine, -sine]; // The angle grows by 90°.
  }

  return { sine: x.isNegative ? -sine : sine, cosine };
}

/** The series of the sine (from x, degree 1) or of the cosine (from 1, degree 0). */
function alternatingSeries(firstTerm: bigint, x: bigint, firstDegree: bigint): bigint {
  const square = (x * x) / one;
  let sum = firstTerm;
  let term = firstTerm;
  for (let n = firstDegree + 2n; term !== 0n; n += 2n) {
    term = (-term * square) / one / (n * (n - 1n));
    sum += term;
  }

  return sum;
}

function arcSineDegrees(sine: bigint): bigint {
  return arcTangentDegrees(sine, integerSquareRoot(one * one - sine * sine));
}

/** The angle whose tangent is opposite / adjacent; adjacent is not negative. */
function arcTangentDegrees(opposite: bigint, adjacent: bigint): bigint {
  if (opposite < 0n) {
    return -arcTangentDegrees(-opposite, adjacent);
  }

  if (opposite > adjacent) {
    return 90n * one - arcTangentDegrees(adjacent, opposite);
  }

  // Halving the angle three times shortens the series.
  const halvings = 3;
  let tangent = (opposite * one) / adjacent;
  for (let i = 0; i < halvings; i++) {
    tangent = (tangent * one) / (one + integerSquareRoot(one * one + tangent * tangent));
  }

  return ((arcTangentSeries(tangent) << BigInt(halvings)) * 180n * one) / fixedPi;
}

function arcTangentSeries(x: bigint): bigint {
  return oddPowerSeries(x, -((x * x) / one));
}

function inverseHyperbolicTangent(x: bigint): bigint {
  return oddPowerSeries(x, (x * x) / one);
}

/** x + x·factor/3 + x·factor²/5 + … */
function oddPowerSeries(x: bigint, factor: bigint): bigint {
  let sum = x;
  let power = x;
  for (let n = 3n; power !== 0n; n += 2n) {
    power = (power * factor) / one;
    sum += power / n;
  }

  return sum;
}

/** The integer square root, rounded down. */
function integerSquareRoot(value: bigint): bigint {
  if (value === 0n) {
    return value;
  }

  // Newton's method falls from a start above the root until it reaches it.
  const bits = value.toString(2).length;
  let root = 1n << BigInt(Math.ceil(bits / 2));
  while (true) {
    const next = (root + value / root) >> 1n;
    if (next >= root) {
      return root;
    }

    root = next;
  }
}
