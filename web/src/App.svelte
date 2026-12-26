<!-- @component Shows one calculator in the showcase and switches between the models. -->
<script lang="ts">
  import { untrack } from 'svelte';
  import { needsAgreement, storeAgreement } from './agreements';
  import { readLastModel, storeLastModel } from './last-model';
  import Menu from './Menu.svelte';
  import type { CalculatorView, Model, ModelCode, ModelOrigin } from './model';
  import { chooseStartModel } from './models';
  import Notice from './Notice.svelte';
  import Showcase from './Showcase.svelte';

  let { models }: { models: Model[] } = $props();

  const startModel = 'HP-35';

  /** The address of the site, without the name of a file, a query, or a hash. */
  const siteAddress = new URL('.', document.baseURI).href;

  let current: Model | undefined = $state.raw();

  /** Undefined while the code of the model is loaded, and if that failed. */
  let code: ModelCode | undefined = $state.raw();

  /** Undefined until an external model reports it. */
  let origin: ModelOrigin | undefined = $state.raw();
  let isWaiting = $state(false);
  let hasFailed = $state(false);

  /** The chosen model while the user is asked whether to load it. The model before stays as it is. */
  let asked: Model | undefined = $state.raw();

  /** Counts the loads, because only the last one matters. */
  let lastLoad = 0;

  let view: CalculatorView | undefined = $state.raw();
  let isMenuOpen = $state(false);

  /** Read anew each time the menu opens, because it can change while the model runs. */
  const engineLine = $derived(isMenuOpen ? view?.getEngineLine() : undefined);

  const entries = $derived((isMenuOpen && view?.getMenu?.()) || []);

  // At the start, nobody is asked.
  untrack(() => show(chooseStartModel(models.filter((model) => !needsAgreement(model)), readLastModel(), startModel)));

  function choose(model: Model): void {
    if (needsAgreement(model)) {
      asked = model;
      return;
    }

    storeLastModel(model.name); // Also if the load fails, so that a reload tries it again.
    show(model);
  }

  function answer(isAgreed: boolean): void {
    const model = asked;
    asked = undefined;
    if (isAgreed && model?.foreignServer) {
      storeAgreement(model.foreignServer);
      choose(model);
    }
  }

  async function show(model: Model | undefined): Promise<void> {
    if (!model || (model === current && !hasFailed)) {
      return;
    }

    const load = ++lastLoad;
    current = model;
    code = undefined;
    origin = model.origin;
    isWaiting = false;
    hasFailed = false;
    try {
      const loaded = await model.load();
      if (load !== lastLoad) {
        return; // The user chose again meanwhile.
      }

      code = loaded;
      if (loaded.ready) {
        isWaiting = true;
        const supplied = await loaded.ready;
        if (load === lastLoad) {
          origin = supplied;
        }
      }
    } catch {
      // The connection is lost, a new version of the site has other files, or an external model does not answer.
      if (load === lastLoad) {
        code = undefined;
        hasFailed = true;
      }
    }

    if (load === lastLoad) {
      isWaiting = false;
    }
  }

  function setMenuOpen(isOpen: boolean): void {
    isMenuOpen = isOpen;
    if (isOpen) {
      view?.releaseHeldKeys();
      findFocusedFrame()?.blur(); // Else it would still get the keys.
    }
  }

  function findFocusedFrame(): HTMLIFrameElement | undefined {
    return document.activeElement instanceof HTMLIFrameElement ? document.activeElement : undefined;
  }

  /** If the focus goes into the frame of an external model, the model itself hears the keys from now on. */
  function leaveWindow(): void {
    // Firefox names the frame only after this event.
    setTimeout(() => {
      if (!findFocusedFrame()) {
        view?.releaseHeldKeys();
      }
    });
  }

  /** While the menu or the notice is open, the keys belong to it. The held ones were released before. */
  function releaseComputerKey(event: KeyboardEvent): void {
    if (!asked && !isMenuOpen) {
      view?.releaseComputerKey(event);
    }
  }

  function pressComputerKey(event: KeyboardEvent): void {
    if (asked) {
      return; // The keys belong to the notice.
    }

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
  onkeyup={releaseComputerKey}
  onblur={leaveWindow}
/>

<Showcase
  name={current?.name}
  year={current?.year}
  {origin}
  address={current?.address ?? siteAddress}
  drawingSize={code?.drawingSize}
  startHeight={code?.startHeight}
  {isWaiting}
  {hasFailed}
>
  {#snippet menu()}
    <Menu
      {models}
      {current}
      {engineLine}
      {entries}
      isOpen={isMenuOpen}
      onopenchange={setMenuOpen}
      onchoose={choose}
      onchooseentry={(id) => view?.chooseMenuEntry?.(id)}
    />
  {/snippet}
  {#key code}
    {#if code}
      <code.component {...code.props} bind:this={view} />
    {/if}
  {/key}
</Showcase>
{#if asked?.foreignServer}
  <Notice name={asked.name} host={new URL(asked.foreignServer).host} onanswer={answer} />
{/if}
