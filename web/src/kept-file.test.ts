import { afterEach, beforeEach, expect, test, vi } from 'vitest';
import type { FileHolder } from './kept-file';

/** Node has no IndexedDB, so each test loads the module anew, with its own storage or none. */
async function load(): Promise<typeof import('./kept-file')> {
  vi.resetModules();
  return import('./kept-file');
}

beforeEach(() => vi.unstubAllGlobals());
afterEach(() => {
  vi.unstubAllGlobals();
  vi.useRealTimers();
});

const key = 'https://models.test/reader/';

/** Enough of IndexedDB for the module: one database with one store, which answers a moment later. */
function createStorage(records = new Map<unknown, unknown>(), { refusesPut = false } = {}) {
  const calls: string[] = [];
  const later = (act: () => void) => setTimeout(act, 0);
  const answer = (result?: unknown) => ({ result }) as IDBRequest;
  const store = {
    get: (key: unknown) => (calls.push('get'), answer(records.get(key))),
    put: (value: unknown, key: unknown) => {
      calls.push('put');
      if (refusesPut) {
        throw new DOMException('full', 'QuotaExceededError');
      }

      records.set(key, value);
      return answer(key);
    },
    delete: (key: unknown) => (calls.push('delete'), records.delete(key), answer()),
  };
  const database = {
    createObjectStore: () => store,
    transaction: () => {
      const transaction: { objectStore: () => typeof store; oncomplete?: () => void } = { objectStore: () => store };
      later(() => transaction.oncomplete?.());
      return transaction;
    },
  };
  const factory = {
    open: () => {
      calls.push('open');
      const request: { result?: unknown; onupgradeneeded?: () => void; onsuccess?: () => void } = {};
      later(() => {
        request.result = database;
        request.onupgradeneeded?.();
        request.onsuccess?.();
      });
      return request;
    },
  };
  vi.stubGlobal('indexedDB', factory);
  return { records, calls };
}

const createFile = (content = '1 2 3', name = 'numbers.txt') =>
  new File([content], name, { type: 'text/plain', lastModified: 86_400_000 });

const storedFile = (content: string, id = 'open') =>
  ({ id, name: 'numbers.txt', type: 'text/plain', lastModified: 86_400_000, content: new TextEncoder().encode(content).buffer });

/** Until the writes that the module does not wait for are done. */
const settle = () => new Promise((resolve) => setTimeout(resolve, 20));

async function findFile(holder: FileHolder): Promise<[string, string, string, string, number] | undefined> {
  const file = await holder.kept?.file;
  return file && [holder.kept!.id, file.name, await file.text(), file.type, file.lastModified];
}

/** REQ-49 */
test('the copy has the content, the name, the type, and the time of the file', async () => {
  const { keepFile } = await load();
  const holder: FileHolder = { kept: undefined };
  const file = createFile();
  keepFile(holder, 'open', file);
  expect(holder.kept?.id).toBe('open');
  const copy = await holder.kept!.file;
  expect(copy).not.toBe(file);
  expect(await findFile(holder)).toEqual(['open', 'numbers.txt', '1 2 3', 'text/plain', 86_400_000]);
});

/** REQ-48 */
test('a file that cannot be copied is kept itself, but not stored', async () => {
  const { records } = createStorage();
  const { keepFile } = await load();
  const holder: FileHolder = { kept: undefined, storageKey: key };
  const file = createFile();
  file.arrayBuffer = () => Promise.reject(new DOMException('gone', 'NotReadableError'));
  keepFile(holder, 'open', file);
  expect(await holder.kept!.file).toBe(file);
  await settle();
  expect(records.size).toBe(0);
});

/** REQ-31 */
test('the copy is stored under the key of the model, with its entry, name, type, and time', async () => {
  const { records } = createStorage();
  const { keepFile } = await load();
  keepFile({ kept: undefined, storageKey: key }, 'other', createFile('kept'));
  await settle();
  expect([...records.keys()]).toEqual([key]);
  const { content, ...rest } = records.get(key) as { content: ArrayBuffer };
  expect(rest).toEqual({ id: 'other', name: 'numbers.txt', type: 'text/plain', lastModified: 86_400_000 });
  expect(content).toBeInstanceOf(ArrayBuffer);
  expect(new TextDecoder().decode(content)).toBe('kept');
});

/** REQ-31 */
test('the stored copy comes back at the next visit', async () => {
  createStorage(new Map([[key, storedFile('kept', 'other')]]));
  const { restoreFile } = await load();
  const holder: FileHolder = { kept: undefined, storageKey: key };
  await restoreFile(holder);
  expect(await findFile(holder)).toEqual(['other', 'numbers.txt', 'kept', 'text/plain', 86_400_000]);
});

/** REQ-31 */
test('a model gets only the copy under its own key', async () => {
  createStorage(new Map([[key, storedFile('private')]]));
  const { restoreFile } = await load();
  const holder: FileHolder = { kept: undefined, storageKey: 'https://models.test/second/' };
  await restoreFile(holder);
  expect(holder.kept).toBeUndefined();
});

/** REQ-31 */
test('without a key, nothing is stored or read', async () => {
  const { calls } = createStorage(new Map([[key, storedFile('private')]]));
  const { forgetFile, keepFile, restoreFile } = await load();
  const holder: FileHolder = { kept: undefined };
  await restoreFile(holder);
  expect(holder.kept).toBeUndefined();
  keepFile(holder, 'open', createFile());
  expect(await findFile(holder)).toEqual(['open', 'numbers.txt', '1 2 3', 'text/plain', 86_400_000]);
  forgetFile(holder);
  await settle();
  expect(calls).toEqual([]);
});

/** REQ-31 */
test('the last selection replaces the stored copy, also if the copy before it ends later', async () => {
  const { records } = createStorage();
  const { keepFile } = await load();
  const holder: FileHolder = { kept: undefined, storageKey: key };
  const slow = createFile('first', 'slow.txt');
  const { promise: finished, resolve: finish } = Promise.withResolvers<void>();
  const read = slow.arrayBuffer.bind(slow);
  slow.arrayBuffer = async () => (await finished, read());
  keepFile(holder, 'open', slow);
  keepFile(holder, 'other', createFile('second'));
  await settle();
  finish();
  await settle();
  const { content, id } = records.get(key) as { content: ArrayBuffer; id: string };
  expect([id, new TextDecoder().decode(content)]).toEqual(['other', 'second']);
});

/** REQ-31 */
test('a selection that cannot be copied deletes the stored copy before it', async () => {
  const { records } = createStorage(new Map([[key, storedFile('old')]]));
  const { keepFile } = await load();
  const file = createFile('new');
  file.arrayBuffer = () => Promise.reject(new DOMException('gone', 'NotReadableError'));
  keepFile({ kept: undefined, storageKey: key }, 'open', file);
  await settle();
  expect(records.size).toBe(0);
});

/** REQ-31 */
test('a selection that the storage refuses deletes the stored copy before it', async () => {
  const { records, calls } = createStorage(new Map([[key, storedFile('old')]]), { refusesPut: true });
  const { keepFile } = await load();
  keepFile({ kept: undefined, storageKey: key }, 'open', createFile('new'));
  await settle();
  expect(calls).toEqual(['open', 'put', 'delete']);
  expect(records.size).toBe(0);
});

/** REQ-32 */
test('a forgotten file is deleted from the storage and does not come back', async () => {
  const { records } = createStorage(new Map([[key, storedFile('dropped')]]));
  const { forgetFile, restoreFile } = await load();
  const holder: FileHolder = { kept: undefined, storageKey: key };
  await restoreFile(holder);
  expect(holder.kept).toBeDefined();
  forgetFile(holder);
  expect(holder.kept).toBeUndefined();
  await settle();
  expect(records.size).toBe(0);
  await restoreFile(holder);
  expect(holder.kept).toBeUndefined();
});

/** REQ-32 */
test('a file forgotten before its copy ends is not stored', async () => {
  const { records } = createStorage();
  const { forgetFile, keepFile } = await load();
  const holder: FileHolder = { kept: undefined, storageKey: key };
  keepFile(holder, 'open', createFile());
  forgetFile(holder);
  await settle();
  expect(records.size).toBe(0);
});

test('the storage is read only once for each page', async () => {
  const { calls, records } = createStorage(new Map([[key, storedFile('kept')]]));
  const { restoreFile } = await load();
  const holder: FileHolder = { kept: undefined, storageKey: key };
  await Promise.all([restoreFile(holder), restoreFile(holder)]);
  records.set(key, storedFile('changed'));
  holder.kept = undefined;
  await restoreFile(holder);
  expect(holder.kept).toBeUndefined();
  expect(calls.filter((call) => call === 'get')).toEqual(['get']);
});

test('a stored copy of another form is left out', async () => {
  createStorage(new Map([[key, { ...storedFile('kept'), content: new Blob(['kept']) }]]));
  const { restoreFile } = await load();
  const holder: FileHolder = { kept: undefined, storageKey: key };
  await restoreFile(holder);
  expect(holder.kept).toBeUndefined();
});

/** REQ-31: the file then lives until the page is closed. */
test.each([
  ['missing', undefined],
  ['refused', { open: () => { throw new DOMException('refused', 'SecurityError'); } }],
  ['failing', {
    open: () => {
      const request: { onerror?: () => void } = {};
      setTimeout(() => request.onerror?.());
      return request;
    },
  }],
])('without a working storage (%s), the file is kept in the memory, silently', async (_, factory) => {
  vi.stubGlobal('indexedDB', factory);
  const { forgetFile, keepFile, restoreFile } = await load();
  const holder: FileHolder = { kept: undefined, storageKey: key };
  await restoreFile(holder);
  expect(holder.kept).toBeUndefined();
  keepFile(holder, 'open', createFile());
  expect(await findFile(holder)).toEqual(['open', 'numbers.txt', '1 2 3', 'text/plain', 86_400_000]);
  await settle();
  forgetFile(holder);
  await settle();
  expect(holder.kept).toBeUndefined();
});

/** REQ-31 */
test('a storage that does not answer holds the model up for 2 seconds at most', async () => {
  vi.useFakeTimers();
  vi.stubGlobal('indexedDB', { open: () => ({}) });
  const { keepFile, restoreFile } = await load();
  const holder: FileHolder = { kept: undefined, storageKey: key };
  let isRestored = false;
  const restoring = restoreFile(holder).then(() => (isRestored = true));
  await vi.advanceTimersByTimeAsync(1_999);
  expect(isRestored).toBe(false);
  await vi.advanceTimersByTimeAsync(1);
  await restoring;
  expect(holder.kept).toBeUndefined();
  keepFile(holder, 'open', createFile());
  await vi.advanceTimersByTimeAsync(2_000);
  expect(await findFile(holder)).toEqual(['open', 'numbers.txt', '1 2 3', 'text/plain', 86_400_000]);
});
