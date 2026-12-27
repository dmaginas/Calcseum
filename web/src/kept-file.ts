import { isRecord } from './messages';

/** The last file that the user selected for an external model. */
export interface KeptFile {
  /** The menu entry with which it was selected. */
  id: string;

  /** Its copy, or the file itself if it could not be copied. */
  file: Promise<File>;
}

/**
 * Holds the file of one model. Nothing may send it. Only this module stores it, and only in the storage of Calcseum,
 * because all models on the server of the owner share one storage and could read the files of each other.
 */
export interface FileHolder {
  kept: KeptFile | undefined;

  /** Under this key the browser keeps a copy for later visits. Without it, the file lives only while the page is open. */
  storageKey?: string | undefined;

  /** The search for the copy of an earlier visit, once for each page. */
  restoring?: Promise<void> | undefined;
}

/** The form of a stored copy. */
interface StoredFile {
  id: string;
  name: string;
  type: string;
  lastModified: number;

  /** Not a `Blob`: WebKit refuses to store one in some cases, for example in a private window. */
  content: ArrayBuffer;
}

const databaseName = 'calcseum';
const storeName = 'files';

/** A storage that does not answer must not hold up the model. */
const longestWait = 2_000;

let database: Promise<IDBDatabase | undefined> | undefined;

export function keepFile(holder: FileHolder, id: string, file: File): void {
  const copy = copyFile(file);
  const kept: KeptFile = { id, file: copy.then((copied) => copied.file) };
  holder.kept = kept;
  const key = holder.storageKey;
  if (key === undefined) {
    return;
  }

  // A file that could not be copied cannot be stored either. Then the copy before it must not come back either.
  void copy.then(async ({ file: copied, content }) => {
    if (holder.kept !== kept) {
      return;
    }

    if (content) {
      const stored: StoredFile = { id, name: copied.name, type: copied.type, lastModified: copied.lastModified, content };
      if ((await useStore('readwrite', (store) => store.put(stored, key))) !== undefined || holder.kept !== kept) {
        return; // A put answers with the key.
      }
    }

    void useStore('readwrite', (store) => store.delete(key));
  });
}

/** The model no longer needs its file. */
export function forgetFile(holder: FileHolder): void {
  holder.kept = undefined;
  const key = holder.storageKey;
  if (key !== undefined) {
    void useStore('readwrite', (store) => store.delete(key));
  }
}

/** Takes the copy of an earlier visit, if there is one. Only the first call of a page looks for it. */
export function restoreFile(holder: FileHolder): Promise<void> {
  const key = holder.storageKey;
  if (key === undefined) {
    return Promise.resolve();
  }

  holder.restoring ??= useStore('readonly', (store) => store.get(key)).then((stored) => {
    if (holder.kept === undefined && isStoredFile(stored)) {
      const { id, name, type, lastModified, content } = stored;
      holder.kept = { id, file: Promise.resolve(new File([content], name, { type, lastModified })) };
    }
  });
  return holder.restoring;
}

/** A `File` only points to the disk. The copy keeps the content of the selection, even if the file changes or disappears. */
async function copyFile(file: File): Promise<{ file: File; content?: ArrayBuffer }> {
  try {
    const content = await file.arrayBuffer();
    return { file: new File([content], file.name, { type: file.type, lastModified: file.lastModified }), content };
  } catch {
    return { file }; // The model finds that it cannot be read, and can tell the user.
  }
}

function isStoredFile(value: unknown): value is StoredFile {
  return isRecord(value) && typeof value.id === 'string' && typeof value.name === 'string'
    && typeof value.type === 'string' && typeof value.lastModified === 'number' && value.content instanceof ArrayBuffer;
}

/**
 * The only way to the storage. It resolves `undefined` if the browser has no storage, refuses it, fails, or does not
 * answer in time, so that the file then lives only while the page is open, without a message.
 */
function useStore<T>(mode: IDBTransactionMode, act: (store: IDBObjectStore) => IDBRequest<T>): Promise<T | undefined> {
  const { promise: late, resolve } = Promise.withResolvers<undefined>();
  const timer = setTimeout(() => resolve(undefined), longestWait);
  const attempt = (async () => {
    const opened = await openDatabase();
    return opened && await runTransaction(opened, mode, act);
  })().catch(() => undefined);
  return Promise.race([attempt, late]).finally(() => clearTimeout(timer));
}

/** One connection for the whole page, so that the writes keep their order. */
function openDatabase(): Promise<IDBDatabase | undefined> {
  database ??= new Promise<IDBDatabase | undefined>((resolve) => {
    const request = indexedDB.open(databaseName, 1);
    request.onupgradeneeded = () => request.result.createObjectStore(storeName);
    request.onsuccess = () => {
      const opened = request.result;
      // Another page needs a new form of the storage.
      opened.onversionchange = () => {
        database = undefined;
        opened.close();
      };
      opened.onclose = () => (database = undefined);
      resolve(opened);
    };
    request.onerror = () => resolve(undefined);
  }).catch(() => undefined);
  return database;
}

function runTransaction<T>(
  opened: IDBDatabase,
  mode: IDBTransactionMode,
  act: (store: IDBObjectStore) => IDBRequest<T>,
): Promise<T> {
  return new Promise((resolve, reject) => {
    const transaction = opened.transaction(storeName, mode);
    const request = act(transaction.objectStore(storeName));
    transaction.oncomplete = () => resolve(request.result);
    transaction.onerror = transaction.onabort = () => reject(transaction.error);
  });
}
