import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { afterEach, beforeEach, expect, test } from 'vitest';
import { build } from 'vite';
import { origins } from './origins';

let folder: string;

beforeEach(() => {
  folder = mkdtempSync(join(tmpdir(), 'calcseum-'));
  writeFileSync(join(folder, 'index.html'), '<p>Site</p>');
});

afterEach(() => rmSync(folder, { recursive: true }));

const complete = { name: 'A', year: '1970', author: 'Ada', version: '1.0.0' };

function buildSite(info: object): Promise<unknown> {
  for (const [name, content] of [['a', info], ['b', { ...complete, name: 'B' }]] as const) {
    mkdirSync(join(folder, 'models', name), { recursive: true });
    writeFileSync(join(folder, 'models', name, 'model.json'), JSON.stringify(content));
  }

  return build({
    root: folder,
    configFile: false,
    logLevel: 'silent',
    build: { write: false },
    plugins: [origins(join(folder, 'models'))],
  });
}

test('models with author and version can be built', () => expect(buildSite(complete)).resolves.toBeDefined());

/** REQ-47 */
test.each(['author', 'version'])('a model without %s stops the build', async (part) => {
  for (const value of [undefined, '', ' ', 1]) {
    await expect(buildSite({ ...complete, [part]: value })).rejects.toThrow(`The model A has no ${part} in a/model.json`);
  }
});
