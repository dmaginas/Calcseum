import { mount } from 'svelte';
import App from './App.svelte';
import { addExternalModels } from './external-models';
import { models } from './models';

// The list comes first, because the model to start with can be in it. Without a top-level "await", which would split
// the site into more files.
void addExternalModels(models, new URL('./models.json', document.baseURI)).then((models) =>
  mount(App, { target: document.body, props: { models } }),
);
