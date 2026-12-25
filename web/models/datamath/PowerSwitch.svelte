<!--
  @component The slide switch in the left edge of the case: the slider is at the upper end when ON
  (datamath-look.md, Switch).
-->
<script lang="ts">
  let { isOn, ontoggle }: { isOn: boolean; ontoggle: () => void } = $props();

  const slot = { x: 66, y: 110, width: 24, height: 120 };

  /** The slot is narrow, so a click beside it counts too. */
  const clickArea = { x: 56, y: 110, width: 50, height: 120 };

  /** A finger needs 44 pixels, also in a window of 360 × 640, where a pixel is almost 3 units. */
  const touchArea = { x: 0, y: 90, width: 156, height: 160 };

  const slider = $derived({ x: slot.x + 3, y: (isOn ? slot.y : slot.y + 60) + 3, width: slot.width - 6, height: 54 });
  const grooves = $derived([1, 2, 3, 4, 5, 6].map((i) => slider.y + (i * slider.height) / 7));

  function press(event: PointerEvent) {
    if (event.button === 0) {
      ontoggle();
    }
  }

  function touch(event: PointerEvent) {
    if (event.pointerType === 'touch') {
      ontoggle();
    }
  }
</script>

<rect {...slot} rx="4" fill="#0A0808" />
<rect {...slider} rx="3" fill="#C3AE85" />
<g stroke-linecap="round">
  {#each grooves as y, i (i)}
    <path d="M {slider.x + 2},{y} h {slider.width - 4}" stroke="#9C875F" stroke-width="3" />
    <path d="M {slider.x + 2},{y + 2.5} h {slider.width - 4}" stroke="#D8C7A2" stroke-width="2" />
  {/each}
</g>

<rect {...touchArea} data-part="touch-area" fill="transparent" onpointerdown={touch} role="presentation" />
<!-- The computer keyboard belongs to the window, so the switch takes no focus. -->
<!-- svelte-ignore a11y_interactive_supports_focus -->
<rect
  {...clickArea}
  class="click-area"
  role="switch"
  aria-label="Power"
  aria-checked={isOn}
  fill="transparent"
  clip-path="url(#datamath-case)"
  onpointerdown={press}
/>

<style>
  .click-area {
    cursor: pointer;
  }
</style>
