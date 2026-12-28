import { expect, test } from 'vitest';
import { describeKey, isCalculatorKey, isForgetMessage, readFileToSave, readMessage } from './messages';

const plain = { code: '', repeat: false, shiftKey: false, ctrlKey: false, altKey: false, metaKey: false };

/** REQ-36 */
test('the content of a message is read', () =>
  expect(
    readMessage({ calcseum: 1, type: 'ready', engineLine: 'Simulator', menu: [{ id: 'a', text: 'A', checked: true }] }),
  ).toEqual({ type: 'ready', engineLine: 'Simulator', menu: [{ id: 'a', text: 'A', checked: true }] }));

/** REQ-46: the address is not part of it, because the app knows the real one. */
test('a message names author and version, but no address', () => {
  const message = readMessage({ calcseum: 1, type: 'ready', author: ' Ada ', version: '1.0.0', address: 'x', url: 'x' });
  expect(message?.origin).toEqual({ author: 'Ada', version: '1.0.0' });
  expect(Object.keys(message!).sort()).toEqual(['engineLine', 'menu', 'origin', 'type']);
});

/** REQ-47 */
test.each([
  {}, { author: 'Ada' }, { version: '1.0.0' },
  { author: '', version: '1.0.0' }, { author: 'Ada', version: ' ' },
  { author: 'Ada', version: 1 }, { author: ['Ada'], version: '1.0.0' },
])('%j is no complete origin', (content) =>
  expect(readMessage({ calcseum: 1, type: 'ready', ...content })).toMatchObject({ type: 'ready', origin: undefined }));

test('line and entries may be missing', () =>
  expect(readMessage({ calcseum: 1, type: 'update' })).toEqual({ type: 'update', engineLine: undefined, menu: [] }));

/** INV-7 */
test.each([
  undefined, null, 'ready', 1, [], {},
  { type: 'ready' },
  { calcseum: 2, type: 'ready' },
  { calcseum: '1', type: 'ready' },
  { calcseum: 1 },
  { calcseum: 1, type: 'start' },
  { calcseum: 1, type: ['ready'] },
])('%j is no message of a model', (data) => expect(readMessage(data)).toBeUndefined());

/** REQ-36: also two entries with the same id, which the menu could not tell apart. */
test('faulty parts are left out', () =>
  expect(
    readMessage({
      calcseum: 1,
      type: 'ready',
      engineLine: 5,
      menu: [
        null, 'a', { id: 'a' }, { text: 'A' }, { id: 1, text: 'A' }, { id: 'a', text: ' ' },
        { id: 'b', text: 'B', checked: 'yes' }, { id: 'b', text: 'Again' }, { id: 'c', text: 'C', checked: false },
      ],
    }),
  ).toEqual({
    type: 'ready',
    engineLine: undefined,
    menu: [{ id: 'b', text: 'B', checked: undefined }, { id: 'c', text: 'C', checked: false }],
  }));

test('a menu that is no list is left out', () =>
  expect(readMessage({ calcseum: 1, type: 'ready', menu: { length: 1 } })?.menu).toEqual([]));

/** REQ-48, and REQ-27 of epic-hp-48gx */
test.each([
  [true, true], ['once', 'once'],
  [false, undefined], ['true', undefined], ['yes', undefined], ['Once', undefined], [1, undefined], [undefined, undefined],
])(
  'an entry with the mark %j is one for a file: %j',
  (file, expected) =>
    expect(readMessage({ calcseum: 1, type: 'ready', menu: [{ id: 'a', text: 'A', file }] })?.menu[0]?.file).toBe(expected),
);

/** REQ-49 */
test.each([
  [{ calcseum: 1, type: 'forget' }, true],
  [{ calcseum: 2, type: 'forget' }, false],
  [{ type: 'forget' }, false],
  [{ calcseum: 1, type: 'update' }, false],
  [{ calcseum: 1, type: ['forget'] }, false],
  ['forget', false],
  [null, false],
])('%j makes the app forget the file: %j', (data, expected) => {
  expect(isForgetMessage(data)).toBe(expected);
  if (expected) {
    expect(readMessage(data)).toBeUndefined(); // It must not empty the menu.
  }
});

/** REQ-28 of epic-hp-48gx */
test('the file that a model wants to save is read', () => {
  const file = new File(['content'], 'object.hp');
  const message = { calcseum: 1, type: 'save', file };
  expect(readFileToSave(message)).toBe(file);
  expect(readMessage(message)).toBeUndefined(); // It must not empty the menu.
});

/** REQ-28 of epic-hp-48gx */
test.each([
  ['another version', { calcseum: 2, type: 'save', file: new File([], 'a') }],
  ['another type', { calcseum: 1, type: 'update', file: new File([], 'a') }],
  ['no file', { calcseum: 1, type: 'save' }],
  ['a text', { calcseum: 1, type: 'save', file: 'a' }],
  ['the form of a file', { calcseum: 1, type: 'save', file: { name: 'a', size: 0 } }],
  ['a file without a name', { calcseum: 1, type: 'save', file: new Blob(['content']) }],
  ['an empty name', { calcseum: 1, type: 'save', file: new File(['content'], '') }],
  ['a blank name', { calcseum: 1, type: 'save', file: new File(['content'], ' ') }],
  ['no message', null],
])('a message with a fault gives no file to save: %s', (_, data) => expect(readFileToSave(data)).toBeUndefined());

test('the description of a key has only the content of the message', () =>
  expect(describeKey({ ...plain, key: '5', extra: 1 } as Parameters<typeof describeKey>[0])).toEqual({ ...plain, key: '5' }));

test.each([
  ['/', {}, true],
  [' ', {}, true],
  ['Enter', {}, true],
  ['Backspace', {}, true],
  ['Delete', {}, true],
  ['Tab', {}, false],
  ['F5', {}, false],
  ['r', { ctrlKey: true }, false],
  ['r', { metaKey: true }, false],
  ['ArrowLeft', { altKey: true }, false],
])('of %j with %j the browser is kept away: %s', (key, modifiers, expected) =>
  expect(isCalculatorKey({ ...plain, key, ...modifiers })).toBe(expected));
