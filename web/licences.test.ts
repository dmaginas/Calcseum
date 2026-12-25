import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { afterEach, beforeEach, expect, test } from 'vitest';
import { findLibraryFolder, readLicence } from './licences';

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
