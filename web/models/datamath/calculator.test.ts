import { describe, expect, test } from 'vitest';
import cases from '../../../tests/cases/datamath.json';
import { DatamathCalculator } from './calculator';
import { type DatamathKey, datamathKeys } from './key';

interface SharedCase {
  group: string;
  source: string;
  /** Keys with the expected displays in brackets: `20÷3=[6.6666666]`. */
  steps: string;
  /** Instead of brackets: the whole text of the display, all nine positions, after the last key. */
  display?: string;
}

/** The C# engine passes the same cases, see tests/Calcseum.Datamath.Tests. */
describe('shared cases', () => {
  test.each(cases as SharedCase[])('$group, $source: $steps', ({ steps, display }) => {
    const calculator = new DatamathCalculator();
    let end = 0;
    let checks = 0;
    for (const step of steps.matchAll(/\[(?<display>[^\]]+)\]|CE|[C0-9.+\-×÷%=]/g)) {
      expect(steps.slice(end, step.index).trim(), 'unknown key').toBe('');
      end = step.index + step[0].length;
      const expected = step.groups?.display;
      if (expected === undefined) {
        calculator.press(step[0] as DatamathKey);
      } else {
        expect(readDisplay(calculator), steps.slice(0, end)).toBe(expected);
        checks++;
      }
    }

    if (display !== undefined) {
      expect(calculator.display).toBe(display);
      checks++;
    }

    expect(end, 'unknown key at the end').toBe(steps.length);
    expect(checks, 'no display in the case').toBeGreaterThan(0);
  });
});

/** Notices when cases are lost. New ones may be added. */
test('the shared cases are complete and name their source', () => {
  const all = cases as SharedCase[];
  expect(all.length).toBeGreaterThanOrEqual(99);
  expect(all.filter(({ display }) => display !== undefined).length).toBeGreaterThanOrEqual(3);
  expect(all.filter(({ source }) => !source?.trim())).toEqual([]);
});

/** INV-3: two calculators do not share anything. */
test('calculators are independent', () => {
  const first = new DatamathCalculator();
  first.press('5');

  expect(new DatamathCalculator().display.trim()).toBe('0.');
  expect(first.display.trim()).toBe('5.');
});

test('there are 19 different keys', () => expect(new Set(datamathKeys).size).toBe(19));

/** The display without dark positions; one space stays after the sign of an overflow. */
function readDisplay({ display }: DatamathCalculator): string {
  expect(display.replace('.', '')).toHaveLength(9);
  return /^[CE]/.test(display) ? `${display[0]} ${display.slice(1).trim()}` : display.trim();
}
