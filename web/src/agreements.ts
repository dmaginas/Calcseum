import { isText } from './messages';
import type { Model } from './model';

/** The servers of other operators from which the user agreed to load models. */
const key = 'calcseum.agreed-servers';

/** If the browser refuses to store data, an agreement counts until the page is closed. */
const agreedNow = new Set<string>();

export function needsAgreement({ foreignServer }: Model): boolean {
  return foreignServer !== undefined && !agreedNow.has(foreignServer) && !readServers().includes(foreignServer);
}

export function storeAgreement(server: string): void {
  agreedNow.add(server);
  try {
    localStorage.setItem(key, JSON.stringify([...new Set([...readServers(), server])]));
  } catch {
    // The next visit asks again.
  }
}

function readServers(): string[] {
  try {
    const servers: unknown = JSON.parse(localStorage.getItem(key) ?? '[]');
    return Array.isArray(servers) ? servers.filter(isText) : [];
  } catch {
    return []; // The browser refuses to store data, or the content is damaged.
  }
}
