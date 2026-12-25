import { cpSync, mkdirSync, rmSync } from 'node:fs';
import { join } from 'node:path';
import { build } from 'vite';

/**
 * Builds a copy of the site twice: with a second model folder, and after its removal. Nothing else changes (REQ-01).
 * The copy is inside of `web`, so that it finds the installed libraries.
 */
export default async function buildSites(): Promise<void> {
  const web = join(import.meta.dirname, '..');
  const copy = join(web, '.test-sites');
  const site = join(copy, 'web');
  const second = join(site, 'models/second');

  rmSync(copy, { recursive: true, force: true });
  for (const path of ['LICENSE', 'README.md', 'src/Calcseum.App/Assets/calcseum.png']) {
    cpSync(join(web, '..', path), join(copy, path));
  }

  mkdirSync(site);
  for (const path of ['index.html', 'licences.ts', 'package.json', 'svelte.config.js', 'tsconfig.json', 'vite.config.ts', 'src', 'models']) {
    cpSync(join(web, path), join(site, path), { recursive: true });
  }

  cpSync(join(import.meta.dirname, 'second-model'), second, { recursive: true });
  await build({ root: site, logLevel: 'warn', build: { outDir: 'with-second-model' } });

  rmSync(second, { recursive: true });
  await build({ root: site, logLevel: 'warn', build: { outDir: 'without-second-model' } });
}
