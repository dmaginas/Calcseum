import ExternalModel from './ExternalModel.svelte';
import { type FileHolder, restoreFile } from './kept-file';
import { isRecord, isText } from './messages';
import type { Model, ModelCode, ModelOrigin } from './model';
import { sortByName } from './models';

/** Longer than this, the visitor does not wait for the list. */
const longestWait = 5_000;

const localHosts = ['localhost', '127.0.0.1'];

/** Adds the models of the list `models.json`. Without a readable list, only the built-in models remain. */
export async function addExternalModels(builtIn: Model[], list: URL): Promise<Model[]> {
  try {
    // Past the cache, so that a changed list counts at once.
    const response = await fetch(list, { cache: 'no-store', signal: AbortSignal.timeout(longestWait) });
    return response.ok ? sortByName([...builtIn, ...readList(await response.json(), builtIn, list)]) : builtIn;
  } catch {
    return builtIn;
  }
}

/**
 * The valid models of the list. The owner writes the list by hand, so a faulty entry must not disturb the others.
 * @param site Any address of the site itself.
 */
export function readList(content: unknown, builtIn: Model[], site: URL): Model[] {
  if (!isRecord(content) || !Array.isArray(content.models)) {
    return [];
  }

  const ownServers = Array.isArray(content.ownServers) ? content.ownServers.map((server) => readAddress(server)?.origin) : [];
  const names = new Set(builtIn.map(({ name }) => identifyName(name)));
  const models: Model[] = [];
  for (const entry of content.models) {
    const model = readEntry(entry, ownServers, site);
    if (model && !names.has(identifyName(model.name))) {
      names.add(identifyName(model.name));
      models.push(model);
    }
  }

  return models;
}

function readEntry(entry: unknown, ownServers: (string | undefined)[], site: URL): Model | undefined {
  if (!isRecord(entry)) {
    return undefined;
  }

  const { name, year, author = '', width, height, startHeight } = entry;
  const url = readAddress(entry.url);
  if (
    !isText(name) || !isText(year) || typeof author !== 'string' || !url || !isAllowed(url, site)
    || !isMeasure(width) || !isMeasure(height) || !isMeasure(startHeight)
  ) {
    return undefined;
  }

  const foreignServer = ownServers.includes(url.origin) ? undefined : url.origin;

  // Outlives the frame, so that the model gets its file again when the user returns to it. Only the browser keeps the
  // file of a model of the owner for later visits: a model of another operator gets it only after a new selection.
  const holder: FileHolder = { kept: undefined, storageKey: foreignServer === undefined ? url.href : undefined };
  return {
    name: name.trim(),
    year,
    author: author.trim() || undefined,
    address: url.href,
    foreignServer,
    // The file of an earlier visit must be there before the model asks for it.
    load: () => restoreFile(holder).then(() => createCode(name, url.href, holder, { width, height }, startHeight)),
  };
}

/** The frame has to be in the page before the model can report that it is ready. */
function createCode(
  name: string,
  url: string,
  holder: FileHolder,
  drawingSize: ModelCode['drawingSize'],
  startHeight: number,
): ModelCode {
  const { promise, resolve, reject } = Promise.withResolvers<ModelOrigin>();
  return {
    component: ExternalModel,
    props: {
      name,
      url,
      holder,
      onready: resolve,
      onfail: () => reject(new Error(`${name} does not answer, or it names no author or no version.`)),
    },
    ready: promise,
    drawingSize,
    startHeight,
  };
}

/** On our own origin, the sandbox of the frame would protect nothing. */
function isAllowed(url: URL, site: URL): boolean {
  const isLocal = localHosts.includes(url.hostname) && localHosts.includes(site.hostname);
  return url.origin !== site.origin && (url.protocol === 'https:' || (url.protocol === 'http:' && isLocal));
}

function readAddress(value: unknown): URL | undefined {
  return typeof value === 'string' && URL.canParse(value) ? new URL(value) : undefined;
}

function isMeasure(value: unknown): value is number {
  return typeof value === 'number' && Number.isFinite(value) && value > 0;
}

function identifyName(name: string): string {
  return name.normalize().toLowerCase();
}
