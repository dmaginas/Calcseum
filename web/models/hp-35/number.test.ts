import { expect, test } from 'vitest';
import { add, create, divide, negate, subtract, zero } from './number';

/** The arithmetic rule: exact, then rounded to 10 digits, ties away from zero. The same tests as in C#. */

test.each([
  [12345678904n, 1_234_567_890n],
  [12345678905n, 1_234_567_891n],
  [-12345678905n, 1_234_567_891n],
  [123456789049999999999n, 1_234_567_890n],
  [123456789050000000001n, 1_234_567_891n],
])('%s is rounded with ties away from zero', (significand, mantissa) =>
  expect(create(significand, 0)).toMatchObject({ mantissa, isNegative: significand < 0n }));

test('rounding up to the next power of ten raises the exponent', () =>
  expect(create(99_999_999_995n, 0)).toMatchObject({ mantissa: 1_000_000_000n, exponent: 11 }));

test.each([
  [1n, 3n, 3_333_333_333n, -1],
  [2n, 3n, 6_666_666_667n, -1],
  [-2n, 3n, 6_666_666_667n, -1],
  [3n, 2n, 1_500_000_000n, 0],
])('%s / %s rounds the exact quotient', (left, right, mantissa, exponent) =>
  expect(divide(create(left, 0), create(right, 0))).toEqual({ isNegative: left < 0n, mantissa, exponent }));

test('an addition rounds the exact sum', () => {
  // 1.000000001 + 5E-10 is a tie, and 1 - 5E-11 too. The other operands miss the tie by their last digit.
  const number = create(1_000_000_001n, -9);
  expect(add(number, create(5n, -10)).mantissa).toBe(1_000_000_002n);
  expect(add(number, create(4_999_999_999n, -19)).mantissa).toBe(1_000_000_001n);

  const one = create(1n, 0);
  expect(subtract(one, create(5n, -11))).toEqual(one);
  expect(subtract(one, create(5_000_000_001n, -20)).mantissa).toBe(9_999_999_999n);
});

test('the smallest number does not change the largest', () => {
  const largest = create(9_999_999_999n, 90);
  expect(add(largest, create(1n, -99))).toEqual(largest);
  expect(subtract(largest, create(1n, -99))).toEqual(largest);
});

test('the range saturates at the top and ends in zero at the bottom', () => {
  const largest = create(9_999_999_999n, 90);
  expect(create(1n, 100)).toEqual(largest);
  expect(create(-1n, 100)).toEqual(negate(largest));
  expect(create(1n, -99).exponent).toBe(-99);
  expect(create(-1n, -100)).toEqual(zero);
});

test('a negative zero is different from zero but calculates like it', () => {
  const negativeZero = negate(zero);
  expect(negativeZero.isNegative).toBe(true);
  expect(add(negativeZero, negativeZero)).toEqual(zero);
  expect(() => divide(create(1n, 0), negativeZero)).toThrow(RangeError);
});
