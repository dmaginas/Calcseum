import { expect, test } from 'vitest';
import type { ModelCode } from './model';
import { chooseStartModel, createModels } from './models';

const load = () => Promise.resolve({} as ModelCode);

function create(...names: string[]) {
  return createModels(
    Object.fromEntries(names.map((name) => [`../models/${name}/model.json`, { name, year: '1970' }])),
    Object.fromEntries(names.map((name) => [`../models/${name}/index.ts`, load])),
  );
}

test('models are sorted by name', () =>
  expect(create('B', 'A', 'HP-35')).toMatchObject([{ name: 'A' }, { name: 'B' }, { name: 'HP-35' }]));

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
  expect(() => createModels({ '../models/a/model.json': { name: 'A', year: '1970' } }, {})).toThrow('no index.ts'));
