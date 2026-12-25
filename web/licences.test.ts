import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { afterEach, beforeEach, describe, expect, test } from 'vitest';
import { build, type Rolldown } from 'vite';
import { findLibraryFolder, licences, readLicence } from './licences';

let folder: string;

beforeEach(() => {
  folder = mkdtempSync(join(tmpdir(), 'calcseum-'));
  writeFileSync(join(folder, 'package.json'), '{ "name": "library", "version": "1.2.3" }');
});

afterEach(() => rmSync(folder, { recursive: true }));

test.each([
  ['/site/node_modules/svelte/src/index.js', '/site/node_modules/svelte'],
  ['C:\\site\\node_modules\\@scope\\part\\index.js?used', 'C:/site/node_modules/@scope/part'],
  ['/site/node_modules/a/node_modules/b/index.js', '/site/node_modules/a/node_modules/b'],
  ['/site/src/main.ts', undefined],
  ['\0vite/preload-helper.js', join('/modules', 'vite')],
])('the library of %j is found', (id, expected) => expect(findLibraryFolder(id, '/modules')).toBe(expected));

test('a module of unknown origin stops the build', () =>
  expect(() => findLibraryFolder('\0other', '/modules')).toThrow('unknown'));

test('the text names the library and its version', () => {
  writeFileSync(join(folder, 'LICENSE.md'), 'Permission is granted\n');
  expect(readLicence(folder)).toBe('library 1.2.3\n\nPermission is granted');
});

/** REQ-27 */
test('a missing licence stops the build', () => {
  mkdirSync(join(folder, 'licences-of-others'));
  expect(() => readLicence(folder)).toThrow('missing');
});

/** REQ-27: builds a small site with these files. */
describe('fonts', () => {
  async function buildSite(files: Record<string, string>): Promise<string> {
    writeFileSync(join(folder, 'index.html'), '<script type="module" src="./main.ts"></script>');
    for (const [name, text] of Object.entries(files)) {
      writeFileSync(join(folder, name), text);
    }

    const result = await build({
      root: folder,
      configFile: false,
      logLevel: 'silent',
      build: { write: false },
      plugins: [licences(join(import.meta.dirname, '..'), join(import.meta.dirname, 'node_modules'))],
    });
    const { output } = result as Rolldown.RolldownOutput;
    const file = output.find(({ fileName }) => fileName === 'licences.txt') as Rolldown.OutputAsset;
    return String(file.source);
  }

  const letters = {
    'main.ts': "import { letters } from './sample.glyphs';\ndocument.title = letters;",
    'sample.glyphs.ts': "export const letters = 'M 0,0';",
  };

  test('the licence beside the letters gets into the site', async () =>
    expect(await buildSite({ ...letters, 'sample.glyphs.licence.txt': 'Open Font License' })).toContain('Open Font License'));

  test('letters without a licence stop the build', () =>
    expect(buildSite(letters)).rejects.toThrow('sample.glyphs.ts is missing'));

  // Vite writes a small file into the code and a large one beside it.
  test.each([['small', 10], ['large', 10_000]])('a %s font file stops the build', async (_, size) => {
    const font = 'x'.repeat(size);
    const inCode = { 'main.ts': "import font from './a.woff2';\ndocument.title = font;", 'a.woff2': font };
    await expect(buildSite(inCode)).rejects.toThrow('The licence of the font');

    const inStyle = {
      'main.ts': "import './a.css';",
      'a.css': "@font-face { font-family: a; src: url('./a.woff2'); }",
      'a.woff2': font,
    };
    await expect(buildSite(inStyle)).rejects.toThrow('The licence of the font');
  });
});
