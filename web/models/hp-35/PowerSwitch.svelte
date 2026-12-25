<!-- @component The slide switch: the slider is at the right end when ON (hp35-look.md, Switch). -->
<script lang="ts">
  let { isOn, ontoggle }: { isOn: boolean; ontoggle: () => void } = $props();

  const slot = { x: 392, y: 487, width: 153, height: 53 };
  const sliderWidth = 105;

  /**
   * A finger needs 44 pixels, also in a window of 360 × 640, where a pixel is 4.82 units, and one more at each
   * end, because some browsers report whole pixels. The area begins at the frame and ends above those of the first keys.
   */
  const touchArea = { x: 353.5, y: 430, width: 230, height: 149 };

  const slider = $derived({
    x: isOn ? slot.x + slot.width - sliderWidth : slot.x, y: slot.y + 3, width: sliderWidth, height: slot.height - 6,
  });

  const grooves = $derived([1, 2, 3, 4, 5, 6, 7].map((i) => slider.x + (i * slider.width) / 8));

  function press(event: PointerEvent): void {
    if (event.button === 0) {
      ontoggle();
    }
  }

  function touch(event: PointerEvent): void {
    if (event.pointerType === 'touch') {
      ontoggle();
    }
  }
</script>

<rect {...touchArea} data-part="touch-area" fill="transparent" onpointerdown={touch} role="presentation" />
<!-- The computer keyboard belongs to the window, so the switch takes no focus. -->
<!-- svelte-ignore a11y_interactive_supports_focus -->
<g role="switch" aria-label="Power" aria-checked={isOn} onpointerdown={press}>
  <rect {...slot} rx="4" fill="#080707" stroke="#25221E" stroke-width="3" />
  <rect {...slider} rx="3" fill="#1B191A" />
  <path d="M {slider.x + 3},{slider.y + 1} h {sliderWidth - 6}" stroke="#4B4749" stroke-width="2" />
  {#each grooves as x, i (i)}
    <path d="M {x},{slider.y + 3} v {slider.height - 5}" stroke="#050505" stroke-width="5" />
    <path d="M {x + 4},{slider.y + 3} v {slider.height - 5}" stroke="#4B4749" stroke-width="2" />
  {/each}
</g>

<style>
  [role='switch'] {
    cursor: pointer;
  }
</style>
