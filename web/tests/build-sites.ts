import { cpSync, mkdirSync, rmSync } from 'node:fs';
import { join } from 'node:path';
import { build } from 'vite';

/**
 * Builds copies of the site: with a second model folder, and after its removal, where nothing else changes (REQ-01);
 * with a model that shows only the display of the HP-35; and without the HP-35 (REQ-26).
 * The copies are inside of `web`, so that they find the installed libraries.
 */
export default async function buildSites(): Promise<void> {
  const web = join(import.meta.dirname, '..');
  const copy = join(web, '.test-sites');
  const site = join(copy, 'web');
  const models = join(site, 'models');
  const buildSite = (outDir: string) => build({ root: site, logLevel: 'warn', build: { outDir } });

  rmSync(copy, { recursive: true, force: true });
  for (const path of ['LICENSE', 'README.md', 'src/Calcseum.App/Assets/calcseum.png']) {
    cpSync(join(web, '..', path), join(copy, path));
  }

  mkdirSync(site);
  for (const path of ['index.html', 'licences.ts', 'origins.ts', 'package.json', 'svelte.config.js', 'tsconfig.json', 'vite.config.ts', 'public', 'src', 'models']) {
    cpSync(join(web, path), join(site, path), { recursive: true });
  }

  for (const [folder, outDir] of [['second-model', 'with-second-model'], ['hp-35-display', 'with-hp-35-display']] as const) {
    cpSync(join(import.meta.dirname, folder), join(models, folder), { recursive: true });
    await buildSite(outDir);
    rmSync(join(models, folder), { recursive: true });
  }

  await buildSite('without-second-model');
  rmSync(join(models, 'hp-35'), { recursive: true });
  await buildSite('without-hp-35');
}
