<!-- @component Shows one calculator in the showcase and switches between the models. -->
<script lang="ts">
  import { untrack } from 'svelte';
  import Menu from './Menu.svelte';
  import type { CalculatorView, Model, ModelCode } from './model';
  import { chooseStartModel } from './models';
  import Showcase from './Showcase.svelte';

  let { models }: { models: Model[] } = $props();

  const startModel = 'HP-35';

  let current: Model | undefined = $state.raw();

  /** Undefined while the code of the model is loaded. */
  let code: ModelCode | undefined = $state.raw();

  let view: CalculatorView | undefined = $state.raw();
  let isMenuOpen = $state(false);

  untrack(() => show(chooseStartModel(models, startModel)));

  async function show(model: Model | undefined): Promise<void> {
    if (!model || model === current) {
      return;
    }

    current = model;
    code = undefined;
    const loaded = await model.load();
    if (model === current) {
      code = loaded; // Else the user chose another model meanwhile.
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

<Showcase name={current?.name} year={current?.year} drawingSize={code?.drawingSize} startHeight={code?.startHeight}>
  {#snippet menu()}
    <Menu {models} {current} isOpen={isMenuOpen} onopenchange={setMenuOpen} onchoose={show} />
  {/snippet}
  {#key code}
    {#if code}
      <code.component bind:this={view} />
    {/if}
  {/key}
</Showcase>
