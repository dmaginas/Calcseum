import { expect, test } from 'vitest';
import type { BuiltInInfo, ModelCode } from './model';
import { chooseStartModel, createModels } from './models';

const info: BuiltInInfo = { name: 'A', year: '1970', author: 'Ada', version: '1.0.0' };
const load = () => Promise.resolve({} as ModelCode);

function create(...names: string[]) {
  return createModels(
    Object.fromEntries(names.map((name) => [`../models/${name}/model.json`, { ...info, name }])),
    Object.fromEntries(names.map((name) => [`../models/${name}/index.ts`, load])),
  );
}

test('models are sorted by name', () =>
  expect(create('B', 'A', 'HP-35')).toMatchObject([{ name: 'A' }, { name: 'B' }, { name: 'HP-35' }]));

/** REQ-46, REQ-34: the menu names only an author from the list. */
test('a built-in model has the author and the version of its folder', () => {
  const [model] = create('A');
  expect(model!.origin).toEqual({ author: 'Ada', version: '1.0.0' });
  expect(model!.author).toBeUndefined();
});

/** REQ-06 */
test.each([
  ['A', 'A'],
  ['HP-35', 'HP-35'],
  [undefined, 'HP-35'],
  ['no longer there', 'HP-35'],
])('with the last model %s, the app starts with %s', (last, expected) =>
  expect(chooseStartModel(create('B', 'HP-35', 'A'), last, 'HP-35')?.name).toBe(expected));

/** REQ-26 */
test('without the start model, the app starts with the first one by name', () =>
  expect(chooseStartModel(create('B', 'A'), undefined, 'HP-35')?.name).toBe('A'));

test('without models, there is nothing to start with', () =>
  expect(chooseStartModel([], undefined, 'HP-35')).toBeUndefined());

test('a model folder without code is an error', () =>
  expect(() => createModels({ '../models/a/model.json': info }, {})).toThrow('no index.ts'));
