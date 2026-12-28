import type { MenuEntry, ModelOrigin } from './model';

/**
 * The messages between the app and an external model. The guide in the repository calcseum-models describes them, and
 * models of other authors depend on them. New types may follow, because both sides ignore the ones they do not know.
 */
export const version = 1;

/** What a model says about itself. */
export interface ModelContent {
  engineLine: string | undefined;
  menu: MenuEntry[];
}

export interface ModelMessage extends ModelContent {
  type: 'ready' | 'update';

  /** Undefined if the author or the version is missing. Only `ready` needs it. */
  origin: ModelOrigin | undefined;
}

export type KeyContent = Pick<
  KeyboardEvent,
  'key' | 'code' | 'repeat' | 'shiftKey' | 'ctrlKey' | 'altKey' | 'metaKey'
>;

/** A keyboard event cannot be sent itself. */
export function describeKey(event: KeyContent): KeyContent {
  const { key, code, repeat, shiftKey, ctrlKey, altKey, metaKey } = event;
  return { key, code, repeat, shiftKey, ctrlKey, altKey, metaKey };
}

/**
 * The app cannot know which keys an external model uses. It keeps the ones with which one calculates from the browser:
 * "/" would open the search of Firefox. Shortcuts stay with the browser.
 */
export function isCalculatorKey({ key, ctrlKey, altKey, metaKey }: KeyContent): boolean {
  return !ctrlKey && !altKey && !metaKey && ([...key].length === 1 || ['Enter', 'Backspace', 'Delete'].includes(key));
}

/** Undefined if this is no message of a model. Foreign code sent it, so faulty parts of the content are left out. */
export function readMessage(data: unknown): ModelMessage | undefined {
  if (!isOfVersion(data) || (data.type !== 'ready' && data.type !== 'update')) {
    return undefined;
  }

  return {
    type: data.type,
    origin: readOrigin(data),
    engineLine: isText(data.engineLine) ? data.engineLine : undefined,
    menu: Array.isArray(data.menu) ? readMenu(data.menu) : [],
  };
}

/** The model no longer needs its file. This message has no content. */
export function isForgetMessage(data: unknown): boolean {
  return isOfVersion(data) && data.type === 'forget';
}

/**
 * The file with which a model answers a choice, so that the user can save it. Undefined if this is no such message, or if
 * the file or its name is missing.
 */
export function readFileToSave(data: unknown): File | undefined {
  const isComplete = isOfVersion(data) && data.type === 'save' && data.file instanceof File && isText(data.file.name);
  return isComplete ? data.file as File : undefined;
}

function isOfVersion(data: unknown): data is Record<string, unknown> {
  return isRecord(data) && data.calcseum === version;
}

function readOrigin({ author, version }: Record<string, unknown>): ModelOrigin | undefined {
  return isText(author) && isText(version) ? { author: author.trim(), version: version.trim() } : undefined;
}

function readMenu(items: unknown[]): MenuEntry[] {
  const entries = new Map<string, MenuEntry>();
  for (const item of items) {
    if (isRecord(item) && isText(item.id) && isText(item.text) && !entries.has(item.id)) {
      const checked = typeof item.checked === 'boolean' ? item.checked : undefined;
      const file = item.file === true || item.file === 'once' ? item.file : undefined;
      entries.set(item.id, { id: item.id, text: item.text, checked, file });
    }
  }

  return [...entries.values()];
}

export function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null;
}

export function isText(value: unknown): value is string {
  return typeof value === 'string' && value.trim() !== '';
}
