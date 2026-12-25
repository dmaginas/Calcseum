import type { Hp35Key } from './key';

type KeyPress = Pick<KeyboardEvent, 'key' | 'ctrlKey' | 'altKey' | 'metaKey'>;

/** The character counts and not the place of the key, because its place depends on the keyboard layout. */
const calculatorKeys = new Map<string, Hp35Key>([
  ...Array.from('0123456789.+', (key) => [key, key as Hp35Key] as const),
  [',', '.'],
  ['-', '−'],
  ['*', '×'],
  ['/', '÷'],
  ['Enter', '↑'],
  ['Backspace', 'CLx'],
  ['Delete', 'CLR'],
  ['e', 'EEX'],
  ['E', 'EEX'],
  ['n', 'CHS'],
  ['N', 'CHS'],
  ['p', 'π'],
  ['P', 'π'],
]);

/** Finds the calculator key for a key of the computer keyboard (hp35-behaviour.md, Computer keyboard). */
export function findCalculatorKey({ key, ctrlKey, altKey, metaKey }: KeyPress): Hp35Key | undefined {
  return ctrlKey || altKey || metaKey ? undefined : calculatorKeys.get(key);
}
