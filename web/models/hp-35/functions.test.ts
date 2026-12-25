import { describe, expect, test } from 'vitest';
import cases from '../../../tests/cases/hp-35-functions.json';
import * as functions from './functions';
import { create, type Hp35Number, isZero, zero } from './number';

interface SharedCase {
  group: string;
  source: string;
  function: string;
  x: string;
  /** Only x^y has it. */
  y?: string;
  /** Ten digits and the exponent, `0`, or `improper`. */
  result: string;
}

const all: SharedCase[] = cases;

const functionsByName: Record<string, (x: Hp35Number, y: Hp35Number) => Hp35Number | undefined> = {
  '√x': functions.squareRoot,
  '1/x': functions.reciprocal,
  ln: functions.naturalLogarithm,
  log: functions.commonLogarithm,
  'e^x': functions.exponential,
  sin: functions.sine,
  cos: functions.cosine,
  tan: functions.tangent,
  arcsin: functions.arcSine,
  arccos: functions.arcCosine,
  arctan: functions.arcTangent,
  'x^y': functions.power,
};

/** Exact, then rounded to 10 digits. The C# engine passes the same cases, see tests/Calcseum.Hp35.Tests. */
describe('shared cases', () => {
  test.each(all)('$group, $source: $function $x $y', ({ function: name, x, y, result }) =>
    expect(write(functionsByName[name]!(read(x), y === undefined ? zero : read(y)))).toBe(result));
});

/** Notices when cases are lost. New ones may be added. */
test('the shared cases are complete and name their source', () => {
  expect(all.length).toBeGreaterThanOrEqual(69);
  expect(all.filter(({ source }) => !source?.trim())).toEqual([]);
});

function read(text: string): Hp35Number {
  const [mantissa = '', power = '0'] = text.split('E');
  const places = mantissa.split('.')[1] ?? '';
  return create(BigInt(mantissa.replace('.', '')), Number(power) - places.length);
}

function write(number: Hp35Number | undefined): string {
  if (!number) {
    return 'improper';
  }

  const text = number.mantissa.toString();
  return (number.isNegative ? '-' : '') + (isZero(number) ? '0' : `${text[0]}.${text.slice(1)}E${number.exponent}`);
}
