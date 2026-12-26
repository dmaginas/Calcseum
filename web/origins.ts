import { globSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import type { Plugin } from 'vite';

/**
 * The build fails if a built-in model does not name its author or its version.
 * @param models The folder with one folder for each model.
 */
export function origins(models: string): Plugin {
  return {
    name: 'calcseum-origins',
    apply: 'build',
    buildStart() {
      for (const file of globSync('*/model.json', { cwd: models })) {
        const info = JSON.parse(readFileSync(join(models, file), 'utf8'));
        for (const part of ['author', 'version']) {
          if (typeof info[part] !== 'string' || info[part].trim() === '') {
            throw new Error(`The model ${info.name} has no ${part} in ${file.replaceAll('\\', '/')}.`);
          }
        }
      }
    },
  };
}
