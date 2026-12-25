import type { Box } from './drawing';
import type { Hp35Key } from './key';

export type KeyColor = 'black' | 'grey' | 'blue' | 'light';

/** A key in the drawing (hp35-look.md, Keys). */
export interface KeyPlace {
  key: Hp35Key;

  /** As `createLabel` reads it. */
  label: string;
  color: KeyColor;

  /** The centre of the opening in the case. */
  x: number;
  y: number;
  opening: Box;

  /** For a finger: the opening and half of the gap to each neighbour, at the outer edges as much as inside. */
  touchArea: Box;

  /** Else it is on the panel above the key. */
  hasLabelOnKey: boolean;
}

type Key = [key: Hp35Key, label: string, color: KeyColor, width?: number];

const smallWidth = 112;
const enterWidth = 315;
const digitWidth = 164;
const height = 100;
const rowDistance = 206;

const functionColumns = [329, 537, 745, 953, 1161];
const digitColumns = [318, 555, 846, 1137];

/** The keys from top to bottom, each row from left to right (manual, cover). */
export const keyPlaces: readonly KeyPlace[] = [
  ...createRow(682, functionColumns, [
    ['x^y', 'x^y', 'black'], ['log', 'log', 'black'], ['ln', 'ln', 'black'], ['e^x', 'e^x', 'black'], ['CLR', 'CLR', 'blue'],
  ]),
  ...createRow(888, functionColumns, [
    ['√x', '√x', 'black'], ['arc', 'arc', 'grey'], ['sin', 'sin', 'grey'], ['cos', 'cos', 'grey'], ['tan', 'tan', 'grey'],
  ]),
  ...createRow(1094, functionColumns, [
    ['1/x', '1/x', 'black'], ['x⇄y', 'x⇄y', 'black'], ['R↓', 'R↓', 'black'], ['STO', 'STO', 'black'], ['RCL', 'RCL', 'black'],
  ]),
  ...createRow(1300, [431, 745, 953, 1161], [
    ['↑', 'ENTER↑', 'blue', enterWidth], ['CHS', 'CH S', 'blue'], ['EEX', 'E EX', 'blue'], ['CLx', 'CL x', 'blue'],
  ]),
  ...createDigitRow(1506, '−', ['7', '8', '9']),
  ...createDigitRow(1712, '+', ['4', '5', '6']),
  ...createDigitRow(1918, '×', ['1', '2', '3']),
  ...createDigitRow(2124, '÷', ['0', '.', 'π']),
];

function createDigitRow(y: number, operation: Hp35Key, others: Hp35Key[]): KeyPlace[] {
  return createRow(y, digitColumns, [
    [operation, operation, 'blue'],
    ...others.map((key): Key => [key, key, 'light', digitWidth]),
  ]);
}

function createRow(y: number, columns: number[], keys: Key[]): KeyPlace[] {
  const openings = keys.map(([, , , width = smallWidth], i) => ({
    x: columns[i]! - width / 2, y: y - height / 2, width, height,
  }));

  /** Half of the gap behind each key but the last one */
  const halfGaps = openings.slice(1).map((next, i) => (next.x - openings[i]!.x - openings[i]!.width) / 2);
  return keys.map(([key, label, color], i) => {
    const opening = openings[i]!;
    const left = halfGaps[i - 1] ?? halfGaps[i]!;
    const right = halfGaps[i] ?? left;
    return {
      key,
      label,
      color,
      x: columns[i]!,
      y,
      opening,
      touchArea: { x: opening.x - left, y: y - rowDistance / 2, width: left + opening.width + right, height: rowDistance },
      hasLabelOnKey: key === '↑' || color === 'light' || '−+×÷'.includes(key),
    };
  });
}
