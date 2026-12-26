import { expect, test } from 'vitest';
import { type FileHolder, keepFile } from './kept-file';

/** REQ-49 */
test('the copy has the content, the name, the type, and the time of the file', async () => {
  const holder: FileHolder = { kept: undefined };
  const file = new File(['1 2 3'], 'numbers.txt', { type: 'text/plain', lastModified: 86_400_000 });
  keepFile(holder, 'open', file);
  expect(holder.kept?.id).toBe('open');
  const copy = await holder.kept!.file;
  expect(copy).not.toBe(file);
  expect(await copy.text()).toBe('1 2 3');
  expect([copy.name, copy.type, copy.lastModified]).toEqual(['numbers.txt', 'text/plain', 86_400_000]);
});

/** REQ-48 */
test('a file that cannot be copied is kept itself', async () => {
  const holder: FileHolder = { kept: undefined };
  const file = new File(['1 2 3'], 'numbers.txt');
  file.arrayBuffer = () => Promise.reject(new DOMException('gone', 'NotReadableError'));
  keepFile(holder, 'open', file);
  expect(await holder.kept!.file).toBe(file);
});
