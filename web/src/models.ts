import type { BuiltInInfo, Model, ModelCode, ModelInfo } from './model';

/** The build puts all folders below `web/models` into these lists. */
const infos = import.meta.glob<BuiltInInfo>('../models/*/model.json', { eager: true, import: 'default' });
const loaders = import.meta.glob<ModelCode>('../models/*/index.ts', { import: 'default' });

export const models = createModels(infos, loaders);

/** Joins the two parts of each model and sorts the models by name. */
export function createModels(
  infos: Record<string, BuiltInInfo>,
  loaders: Record<string, () => Promise<ModelCode>>,
): Model[] {
  return sortByName(
    Object.entries(infos).map(([path, { name, year, author, version }]) => {
      const load = loaders[path.replace(/model\.json$/, 'index.ts')];
      if (!load) {
        throw new Error(`The folder of ${path} has no index.ts.`);
      }

      return { name, year, origin: { author, version }, load };
    }),
  );
}

export function sortByName<T extends ModelInfo>(models: T[]): T[] {
  return models.toSorted((left, right) => left.name.localeCompare(right.name, 'en'));
}

/** The first of the names that is the name of a model, or the first model by name if they are all missing. */
export function chooseStartModel<T extends ModelInfo>(
  sorted: readonly T[],
  ...names: (string | undefined)[]
): T | undefined {
  return names.map((name) => sorted.find((model) => model.name === name)).find((model) => model) ?? sorted[0];
}
