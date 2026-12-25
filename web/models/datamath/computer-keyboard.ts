import type { DatamathKey } from './key';

type KeyPress = Pick<KeyboardEvent, 'key' | 'ctrlKey' | 'altKey' | 'metaKey'>;

/** The character counts and not the place of the key, because its place depends on the keyboard layout. */
const calculatorKeys = new Map<string, DatamathKey>([
  ...Array.from('0123456789.+-%=', (key) => [key, key as DatamathKey] as const),
  [',', '.'],
  ['*', '×'],
  ['/', '÷'],
  ['Enter', '='],
  ['Backspace', 'CE'],
  ['Delete', 'C'],
]);

/** Finds the calculator key for a key of the computer keyboard (datamath-behaviour.md, Computer keyboard). */
export function findCalculatorKey({ key, ctrlKey, altKey, metaKey }: KeyPress): DatamathKey | undefined {
  return ctrlKey || altKey || metaKey ? undefined : calculatorKeys.get(key);
}
