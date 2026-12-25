/** The site shares its storage with the other pages of the same web server. */
const key = 'calcseum.last-model';

/** The name of the model chosen last. */
export function readLastModel(): string | undefined {
  try {
    return localStorage.getItem(key) ?? undefined;
  } catch {
    return undefined; // The browser refuses to store data.
  }
}

export function storeLastModel(name: string): void {
  try {
    localStorage.setItem(key, name);
  } catch {
    // Without storage, the next visit begins with the start model.
  }
}
