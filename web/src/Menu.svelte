<!-- @component The menu button, and under it the models, the line about the engine, the entries of the model, and the licences. -->
<script lang="ts">
  import type { MenuEntry, Model } from './model';

  interface Props {
    models: Model[];
    current: Model | undefined;

    /** Undefined while no calculator is shown. */
    engineLine: string | undefined;

    /** The entries that the current model adds. */
    entries: MenuEntry[];
    isOpen: boolean;
    onopenchange: (isOpen: boolean) => void;
    onchoose: (model: Model) => void;
    onchooseentry: (id: string) => void;
  }

  let { models, current, engineLine, entries, isOpen, onopenchange, onchoose, onchooseentry }: Props = $props();

  let button: HTMLButtonElement;

  // With the focus on the button, Enter would open the menu again instead of pressing a key of the calculator.
  $effect(() => {
    if (!isOpen) {
      button.blur();
    }
  });

  function choose(model: Model): void {
    onopenchange(false);
    onchoose(model);
  }

  function chooseEntry(id: string): void {
    onopenchange(false);
    onchooseentry(id);
  }
</script>

<nav>
  <button class="open" bind:this={button} aria-expanded={isOpen} onclick={() => onopenchange(!isOpen)}>
    <svg viewBox="0 0 16 16" aria-hidden="true"><path d="M 2,4 H 14 M 2,8 H 14 M 2,12 H 14" /></svg>
    Menu
  </button>
  {#if isOpen}
    <!-- Takes the click beside the menu, so that it only closes the menu. Escape does the same.
         Safari on iOS reports no click for a tap on such an element, so the pointer counts. -->
    <div class="outside" role="presentation" onpointerdown={() => onopenchange(false)}></div>
    <ul>
      {#each models as model (model.name)}
        <li>
          <button aria-current={model === current} onclick={() => choose(model)}>
            <span>{model.name}{#if model.author}{' '}<small>by {model.author}</small>{/if}</span>
          </button>
        </li>
      {/each}
      {#if engineLine}
        <li class="engine">{engineLine}</li>
      {/if}
      {#each entries as { id, text, checked } (id)}
        <li>
          <button aria-pressed={checked} onclick={() => chooseEntry(id)}>{text}</button>
        </li>
      {/each}
      <li class="last">
        <a href="./licences.txt" target="_blank" rel="noopener" onclick={() => onopenchange(false)}>Licences</a>
      </li>
    </ul>
  {/if}
</nav>

<style>
  nav {
    position: relative;
    z-index: 1;
    width: max-content;
  }

  button,
  a {
    box-sizing: border-box;
    display: flex;
    align-items: center;
    width: 100%;
    min-height: 44px;
    padding: 0 16px;
    border: 0;
    background: none;
    color: inherit;
    font: inherit;
    text-decoration: none;
    cursor: pointer;
  }

  /* Above the area that closes the menu, so that a second click closes it too. */
  .open {
    position: relative;
    z-index: 1;
    gap: 8px;
    border-radius: 8px;
  }

  button:hover,
  a:hover {
    background: rgb(0 0 0 / 6%);
  }

  svg {
    width: 16px;
    height: 16px;
    stroke: currentColor;
    stroke-width: 1.5;
    stroke-linecap: round;
  }

  .outside {
    position: fixed;
    inset: 0;
  }

  ul {
    position: absolute;
    top: 100%;
    left: 0;
    box-sizing: border-box;
    width: max-content;
    min-width: 200px;
    max-width: calc(100vw - 24px);
    max-height: calc(100dvh - 60px);
    overflow-y: auto;
    margin: 0;
    padding: 6px 0;
    border-radius: 8px;
    background: #fff;
    box-shadow: 0 8px 32px rgb(40 44 52 / 28%);
    list-style: none;
    overflow-wrap: anywhere;
  }

  li button {
    text-align: left;
  }

  li button::before {
    content: '';
    flex: none;
    width: 24px;
  }

  li button[aria-current='true']::before,
  li button[aria-pressed='true']::before {
    content: '✓';
  }

  small {
    color: #62656b;
    font-size: 14px;
  }

  .engine {
    padding: 6px 16px 6px 40px;
    color: #62656b;
    font-size: 14px;
  }

  .last {
    margin-top: 6px;
    padding-top: 6px;
    border-top: 1px solid #e3e3e1;
  }

  a {
    padding-left: 40px;
  }
</style>
