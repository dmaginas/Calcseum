<!--
  @component A bright museum showcase, drawn only with gradients: the back wall, the plinth with the label, and the
  edges of the glass. The calculator stands on the plinth.
-->
<script lang="ts">
  import type { Snippet } from 'svelte';
  import type { ModelCode } from './model';

  interface Props extends Partial<Pick<ModelCode, 'drawingSize' | 'startHeight'>> {
    name: string | undefined;
    year: string | undefined;
    menu: Snippet;
    children: Snippet;
  }

  let { name, year, drawingSize = { width: 1, height: 2 }, startHeight = 700, menu, children }: Props = $props();
</script>

<main style:--start-height="{startHeight}px" style:--ratio={drawingSize.width / drawingSize.height}>
  <header>{@render menu()}</header>
  <div class="wall">
    <div class="calculator">{@render children()}</div>
  </div>
  <footer>
    {#if name}
      <div class="label">
        <strong>{name}</strong>
        <span>{year}</span>
      </div>
    {/if}
  </footer>
  <div class="glass"></div>
</main>

<style>
  :global(html) {
    background: #eeedea;
    color: #2b2d31;
    font: 16px/1.3 system-ui, sans-serif;
    color-scheme: light;
    -webkit-text-size-adjust: 100%;
    text-size-adjust: 100%;
    touch-action: manipulation;
  }

  :global(body) {
    margin: 0;
  }

  main {
    --menu-height: 52px;

    /* The plinth grows only when the calculator has its largest size. */
    --plinth-height: clamp(76px, (100dvh - var(--menu-height) - var(--start-height)) * 0.6, 240px);

    position: relative;
    isolation: isolate;
    display: grid;
    grid-template: var(--menu-height) minmax(0, 1fr) var(--plinth-height) / minmax(0, 1fr);
    height: 100dvh;

    /* A faint reflection, behind the calculator so that its colours stay as they are, and the back wall. */
    background:
      linear-gradient(105deg, transparent 12%, rgb(255 255 255 / 45%) 12.2% 17%, transparent 17.2% 19%, rgb(255 255 255 / 30%) 19.2% 20.5%, transparent 20.7%),
      radial-gradient(ellipse 75% 65% at 50% 35%, #fff, #f3f2ef 60%, #dfdedb);
  }

  header {
    padding: 4px 12px;
  }

  .wall {
    container-type: size;
    display: grid;
    place-items: end center;
    margin: 0 8px;
  }

  .calculator {
    position: relative;
    isolation: isolate;
    height: min(var(--start-height), 100cqh, 100cqw / var(--ratio));
    aspect-ratio: var(--ratio);
  }

  /* The shadow on the back wall, and the darker one where the calculator stands. */
  .calculator::before,
  .calculator::after {
    content: '';
    position: absolute;
    z-index: -1;
  }

  .calculator::before {
    inset: 8% 9% 6%;
    border-radius: 24px;
    box-shadow: 14px 18px 48px 12px rgb(60 56 48 / 32%);
  }

  .calculator::after {
    inset: auto 0 0;
    height: 5%;
    background: radial-gradient(closest-side, rgb(40 36 30 / 55%), transparent);
  }

  /* The top of the plinth lies behind the calculator, its front carries the label. */
  footer {
    position: relative;
    display: grid;
    place-items: center;
    background: linear-gradient(#fff, #efeeeb);
    box-shadow: 0 -1px 0 #d3d1cc;
  }

  footer::before {
    content: '';
    position: absolute;
    z-index: -1;
    inset: -28px 0 100%;
    background: linear-gradient(#e9e8e4, #fbfbfa);
    clip-path: polygon(3% 0, 97% 0, 100% 100%, 0 100%);
  }

  .label {
    display: grid;
    gap: 2px;
    padding: 8px 20px;
    border: 1px solid #dddbd6;
    background: #fff;
    box-shadow: 0 1px 4px rgb(40 44 52 / 18%);
    text-align: center;
  }

  .label span {
    color: #62656b;
    font-size: 14px;
  }

  /* The edges of the glass: a light line between two darker ones. */
  .glass {
    position: absolute;
    inset: 0;
    pointer-events: none;
    background:
      linear-gradient(90deg, #a9bdbd, #f4ffff 2px 4px, #b9cbcb 6px, transparent 7px calc(100% - 7px), #b9cbcb calc(100% - 6px), #f4ffff calc(100% - 4px) calc(100% - 2px), #a9bdbd),
      linear-gradient(#a9bdbd, #f4ffff 2px 3px, #b9cbcb 5px, transparent 6px);
  }
</style>
