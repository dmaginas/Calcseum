import { mount } from 'svelte';
import App from './App.svelte';
import { models } from './models';

mount(App, { target: document.body, props: { models } });
