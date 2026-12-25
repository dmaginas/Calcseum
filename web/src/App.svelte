<!-- @component Shows one calculator in the showcase and switches between the models. -->
<script lang="ts">
  import { untrack } from 'svelte';
  import { readLastModel, storeLastModel } from './last-model';
  import Menu from './Menu.svelte';
  import type { CalculatorView, Model, ModelCode } from './model';
  import { chooseStartModel } from './models';
  import Showcase from './Showcase.svelte';

  let { models }: { models: Model[] } = $props();

  const startModel = 'HP-35';

  let current: Model | undefined = $state.raw();

  /** Undefined while the code of the model is loaded, and if that failed. */
  let code: ModelCode | undefined = $state.raw();
  let hasFailed = $state(false);

  /** Counts the loads, because only the last one matters. */
  let lastLoad = 0;

  let view: CalculatorView | undefined = $state.raw();
  let isMenuOpen = $state(false);

  /** Read anew each time the menu opens, because it can change while the model runs. */
  const engineLine = $derived(isMenuOpen ? view?.getEngineLine() : undefined);

  untrack(() => show(chooseStartModel(models, readLastModel(), startModel)));

  function choose(model: Model): void {
    storeLastModel(model.name); // Also if the load fails, so that a reload tries it again.
    show(model);
  }

  async function show(model: Model | undefined): Promise<void> {
    if (!model || (model === current && !hasFailed)) {
      return;
    }

    const load = ++lastLoad;
    current = model;
    code = undefined;
    hasFailed = false;
    let loaded: ModelCode | undefined;
    try {
      loaded = await model.load();
    } catch {
      // The connection is lost, or a new version of the site has other files.
    }

    if (load === lastLoad) {
      code = loaded; // Else the user chose again meanwhile.
      hasFailed = !loaded;
    }
  }

  function setMenuOpen(isOpen: boolean): void {
    isMenuOpen = isOpen;
    if (isOpen) {
      view?.releaseHeldKeys();
    }
  }

  function pressComputerKey(event: KeyboardEvent): void {
    if (isMenuOpen) {
      if (event.key === 'Escape') {
        setMenuOpen(false);
      }

      return;
    }

    // Who reached the menu button with Tab opens the menu with it.
    const isForButton = event.target instanceof HTMLButtonElement && (event.key === 'Enter' || event.key === ' ');
    if (!isForButton) {
      view?.pressComputerKey(event);
    }
  }
</script>

<svelte:window
  onkeydown={pressComputerKey}
  onkeyup={(event) => view?.releaseComputerKey(event)}
  onblur={() => view?.releaseHeldKeys()}
/>

<Showcase name={current?.name} year={current?.year} drawingSize={code?.drawingSize} startHeight={code?.startHeight} {hasFailed}>
  {#snippet menu()}
    <Menu {models} {current} {engineLine} isOpen={isMenuOpen} onopenchange={setMenuOpen} onchoose={choose} />
  {/snippet}
  {#key code}
    {#if code}
      <code.component bind:this={view} />
    {/if}
  {/key}
</Showcase>
