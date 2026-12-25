import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import type { Plugin } from 'vite';

/**
 * Writes `licences.txt` into the built site: the licence of Calcseum and of each library whose code is in the site.
 * The build fails if one is missing.
 * @param repository The folder with LICENSE and README.md.
 * @param modules The folder `node_modules`.
 */
export function licences(repository: string, modules: string): Plugin {
  return {
    name: 'calcseum-licences',
    apply: 'build',
    generateBundle(_, bundle) {
      const ids = Object.values(bundle).flatMap((file) => (file.type === 'chunk' ? Object.keys(file.modules) : []));
      const folders = new Set(ids.map((id) => findLibraryFolder(id, modules)).filter((folder) => folder !== undefined));
      const texts = [readOwnLicence(repository), ...[...folders].sort().map(readLicence)];
      this.emitFile({ type: 'asset', fileName: 'licences.txt', source: texts.join(`\n\n${'-'.repeat(80)}\n\n`) + '\n' });
    },
  };
}

/** The folder of the library that a module of the site belongs to, or undefined for our own code. */
export function findLibraryFolder(id: string, modules: string): string | undefined {
  const path = id.replaceAll('\\', '/');

  // The build tools add small helpers of their own. They have no file: "\0vite/preload-helper.js".
  if (path.startsWith('\0')) {
    const tool = /^\0(vite|rolldown)\//.exec(path)?.[1];
    if (!tool) {
      throw new Error(`The licence of the module ${JSON.stringify(id)} is unknown.`);
    }

    return join(modules, tool);
  }

  // The last one counts, because a library can bring others in a folder of its own.
  return /^.*\/node_modules\/(?:@[^/]+\/)?[^/]+/.exec(path)?.[0];
}

/** Name, version, and licence text of the library in a folder. */
export function readLicence(folder: string): string {
  const file = existsSync(folder) && readdirSync(folder).find((name) => /^licen[cs]e(\.(md|txt))?$/i.test(name));
  if (!file) {
    throw new Error(`The licence of the library in ${folder} is missing.`);
  }

  const { name, version } = JSON.parse(readFileSync(join(folder, 'package.json'), 'utf8'));

  // Vite also lists the libraries that it uses while it builds. Their code is not in the site.
  const text = readFileSync(join(folder, file), 'utf8').split('# Licenses of bundled dependencies')[0]!;
  return `${name} ${version}\n\n${text.trim()}`;
}

/** Two paragraphs stand only in the README, and scripts/package.ps1 uses them too. */
function readOwnLicence(repository: string): string {
  const paragraphs = readFileSync(join(repository, 'README.md'), 'utf8').split(/(?:\r?\n){2,}/);
  const notes = ['The MIT licence does not cover the name', 'Calcseum is an independent project'].map((start) => {
    const found = paragraphs.filter((paragraph) => paragraph.startsWith(start));
    if (found.length !== 1) {
      throw new Error(`The README does not have exactly one paragraph that begins with "${start}".`);
    }

    return found[0]!.trim();
  });
  return ['Calcseum', readFileSync(join(repository, 'LICENSE'), 'utf8').trim(), ...notes].join('\n\n');
}
