import { cpSync, mkdirSync, rmSync } from 'node:fs';
import { join } from 'node:path';
import { build } from 'vite';

/**
 * Builds copies of the site: with a second model folder, and after its removal, where nothing else changes (REQ-01).
 * The copies are inside of `web`, so that they find the installed libraries.
 */
export default async function buildSites(): Promise<void> {
  const web = join(import.meta.dirname, '..');
  const copy = join(web, '.test-sites');
  const site = join(copy, 'web');
  const buildSite = (outDir: string) => build({ root: site, logLevel: 'warn', build: { outDir } });

  rmSync(copy, { recursive: true, force: true });
  for (const path of ['LICENSE', 'README.md', 'src/Calcseum.App/Assets/calcseum.png']) {
    cpSync(join(web, '..', path), join(copy, path));
  }

  mkdirSync(site);
  for (const path of ['index.html', 'licences.ts', 'origins.ts', 'package.json', 'svelte.config.js', 'tsconfig.json', 'vite.config.ts', 'public', 'src', 'models']) {
    cpSync(join(web, path), join(site, path), { recursive: true });
  }

  const second = join(site, 'models/second-model');
  cpSync(join(import.meta.dirname, 'second-model'), second, { recursive: true });
  await buildSite('with-second-model');
  rmSync(second, { recursive: true });
  await buildSite('without-second-model');
}
