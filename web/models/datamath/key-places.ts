import type { DatamathKey } from './key';

export type KeyColor = 'beige' | 'white' | 'orange';

/** A key in the drawing, given by its centre (datamath-look.md, Keys). */
export interface KeyPlace {
  key: DatamathKey;
  color: KeyColor;
  x: number;
  y: number;
  width: number;
}

export const keyHeight = 110;

/** The widths of the keys; 0 and = are wide. */
export const keyWidths = { small: 110, wide: 182 };

const columns = [200.5, 343.5, 486.5, 629.5];

/** The keys from top to bottom, each row from left to right (datamath-behaviour.md, Keys). */
export const keyPlaces: readonly KeyPlace[] = [
  ...createRow(653, ['C', 'CE', '%', '÷']),
  ...createRow(796.5, ['7', '8', '9', '×']),
  ...createRow(940, ['4', '5', '6', '-']),
  ...createRow(1083.5, ['1', '2', '3', '+']),
  { key: '0', color: 'white', x: 236.5, y: 1227, width: keyWidths.wide },
  { key: '.', color: 'white', x: 415, y: 1227, width: keyWidths.small },
  { key: '=', color: 'orange', x: 593.5, y: 1227, width: keyWidths.wide },
];

function createRow(y: number, keys: DatamathKey[]): KeyPlace[] {
  return keys.map((key, i) => ({
    key,
    color: /\d/.test(key) ? 'white' : 'beige',
    x: columns[i]!,
    y,
    width: keyWidths.small,
  }));
}
