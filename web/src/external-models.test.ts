import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { afterEach, expect, test, vi } from 'vitest';
import { addExternalModels, readList } from './external-models';
import type { Model, ModelCode } from './model';

const site = new URL('https://calcseum.test/products/calcseum/models.json');
const localSite = new URL('http://localhost:5173/models.json');
const builtIn: Model[] = [{ name: 'Built-in', year: '1970', load: () => Promise.resolve({} as ModelCode) }];
const valid = { name: 'A', year: '1980', url: 'https://models.test/a/', width: 300, height: 400, startHeight: 500 };

const read = (entries: unknown[], page = site) => readList({ ownServers: [], models: entries }, builtIn, page);
const readNames = (entries: unknown[], page = site) => read(entries, page).map(({ name }) => name);

afterEach(() => vi.unstubAllGlobals());

/** REQ-32 */
test('a valid entry becomes a model', async () => {
  const [model] = read([{ ...valid, author: 'Ada' }]);
  expect(model).toMatchObject({ name: 'A', year: '1980', author: 'Ada', address: 'https://models.test/a/' });
  expect(await model!.load()).toMatchObject({
    props: { url: 'https://models.test/a/' },
    drawingSize: { width: 300, height: 400 },
    startHeight: 500,
  });
});

/** REQ-34 */
test.each([undefined, '', ' '])('the author %j is none', (author) =>
  expect(read([{ ...valid, author }])[0]).toMatchObject({ name: 'A', author: undefined }));

/** REQ-33 */
test.each([
  null, 'A', [],
  ...['name', 'year', 'url', 'width', 'height', 'startHeight'].map((part) => ({ ...valid, [part]: undefined })),
  { ...valid, name: '' },
  { ...valid, name: 35 },
  { ...valid, year: 1980 },
  { ...valid, author: 1 },
  { ...valid, url: 'a/' },
  { ...valid, url: 'http://models.test/a/' },
  { ...valid, url: 'http://localhost:8080/' },
  { ...valid, url: 'javascript:alert(1)' },
  { ...valid, url: 'data:text/html,A' },
  { ...valid, url: 'https://calcseum.test/a/' },
  { ...valid, url: 'https://CALCSEUM.test:443/a/' },
  { ...valid, width: 0 },
  { ...valid, height: -1 },
  { ...valid, startHeight: '500' },
])('only the faulty entry %j is left out', (entry) =>
  expect(readNames([entry, { ...valid, name: 'B' }])).toEqual(['B']));

/** REQ-33 */
test('of equal names the first stays, and a built-in model before all', () => {
  const models = read([{ ...valid, name: 'BUILT-IN' }, valid, { ...valid, name: 'a', year: '1990' }]);
  expect(models).toMatchObject([{ name: 'A', year: '1980' }]);
});

test('a faulty entry does not take a name', () =>
  expect(read([{ ...valid, width: 0 }, { ...valid, year: '1990' }])).toMatchObject([{ year: '1990' }]));

/** REQ-33: the exception for authors and tests. */
test.each([
  ['http://localhost:8080/', ['A']],
  ['http://127.0.0.1:8080/', ['A']],
  ['http://localhost:5173/a/', []],
  ['http://192.168.0.10/', []],
  ['http://localhost.models.test/', []],
  ['ftp://localhost/', []],
])('while Calcseum runs on localhost, %s gives %j', (url, names) =>
  expect(readNames([{ ...valid, url }], localSite)).toEqual(names));

/** REQ-35, REQ-45 */
test.each([
  [['https://models.test'], undefined],
  [['https://models.test/'], undefined],
  [['https://other.test', 5, 'x'], 'https://models.test'],
  [['http://models.test'], 'https://models.test'],
  [undefined, 'https://models.test'],
  ['https://models.test', 'https://models.test'],
])('with the own servers %j, the foreign server is %s', (ownServers, foreignServer) =>
  expect(readList({ ownServers, models: [valid] }, builtIn, site)[0]).toHaveProperty('foreignServer', foreignServer));

/** REQ-33 */
test.each([null, [], 'x', {}, { models: {} }])('the list %j has no models', (content) =>
  expect(readList(content, builtIn, site)).toEqual([]));

test('the models of the list are sorted in between', async () => {
  vi.stubGlobal('fetch', () => Promise.resolve(Response.json({ models: [{ ...valid, name: 'Z' }, valid] })));
  expect((await addExternalModels(builtIn, site)).map(({ name }) => name)).toEqual(['A', 'Built-in', 'Z']);
});

/** REQ-33 */
test.each([
  ['404', () => Promise.resolve(Response.json({ models: [valid] }, { status: 404 }))],
  ['no JSON', () => Promise.resolve(new Response('<!doctype html>'))],
  ['no connection', () => Promise.reject(new TypeError('failed'))],
])('with %s as list, the built-in models remain', async (_, fetch) => {
  vi.stubGlobal('fetch', fetch);
  expect(await addExternalModels(builtIn, site)).toEqual(builtIn);
});

/** REQ-45: the list that the build ships. */
test('the shipped list names the server of the owner and has no faulty entry', () => {
  const list = JSON.parse(readFileSync(join(import.meta.dirname, '../public/models.json'), 'utf8'));
  expect(list.ownServers).toEqual(['https://calcseum-models.emaginasion.com']);
  expect(readList(list, [], site)).toHaveLength(list.models.length);
});
