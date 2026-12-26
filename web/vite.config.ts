import { createRequire } from 'node:module';
import { dirname, resolve } from 'node:path';
import { svelte } from '@sveltejs/vite-plugin-svelte';
import { defineConfig } from 'vitest/config';
import { licences } from './licences.ts';
import { origins } from './origins.ts';

const repository = resolve(import.meta.dirname, '..');
const modules = dirname(dirname(createRequire(import.meta.url).resolve('vite/package.json')));

export default defineConfig({
  // Relative paths, so that the built folder works in any folder of a web server.
  base: './',
  plugins: [svelte(), licences(repository, modules), origins(resolve(import.meta.dirname, 'models'))],
  build: {
    rolldownOptions: {
      output: {
        // The file of a model has the name of its folder.
        chunkFileNames: ({ facadeModuleId }) => {
          const folder = /\/models\/([^/]+)\/index\.ts$/.exec(facadeModuleId?.replaceAll('\\', '/') ?? '')?.[1];
          return `assets/${folder ?? '[name]'}-[hash].js`;
        },
      },
    },
  },
  test: {
    include: ['*.test.ts', '{src,models}/**/*.test.ts'],
  },
});
