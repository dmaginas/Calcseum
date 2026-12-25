<!-- @component A flat key with bevelled edges. It counts when it goes down, as in the desktop app. -->
<script lang="ts">
  import { type KeyColor, type KeyPlace, keyHeight } from './key-places';
  import { keyLabels } from './line-labels';

  interface Props {
    place: KeyPlace;
    isDown: boolean;
    onpress: (event: PointerEvent) => void;
  }

  let { place, isDown, onpress }: Props = $props();

  const radius = 8;
  const edgeWidth = 4;
  const travel = 4;

  const colors: Record<KeyColor, { top: string; light: string; dark: string }> = {
    beige: { top: '#C3AE85', light: '#D8C7A2', dark: '#9C875F' },
    white: { top: '#ECE7DE', light: '#FFFFFF', dark: '#B9B4AA' },
    orange: { top: '#FF7A1E', light: '#FFA04F', dark: '#C95A0C' },
  };

  const names: Partial<Record<string, string>> = {
    '.': 'decimal point', '+': 'plus', '-': 'minus', '×': 'times', '÷': 'divided by', '%': 'percent', '=': 'equals',
  };

  const color = $derived(colors[place.color]);
  const label = $derived(keyLabels[place.key]);
  const cap = $derived({
    x: place.x - place.width / 2,
    y: place.y - keyHeight / 2,
    width: place.width,
    height: keyHeight,
    rx: radius,
  });

  /** The light and the dark edge meet at the corners in an angle of 45°. */
  const upperLeftHalf = $derived.by(() => {
    const half = keyHeight / 2;
    const [right, bottom] = [cap.x + cap.width, cap.y + cap.height];
    return `M ${cap.x},${cap.y} H ${right} L ${right - half},${place.y} H ${cap.x + half} L ${cap.x},${bottom} Z`;
  });
  const clipId = $derived(`datamath-edge-${place.x}-${place.y}`);
</script>

<!-- The computer keyboard belongs to the window, so a key takes no focus. -->
<!-- svelte-ignore a11y_interactive_supports_focus -->
<g role="button" aria-label={names[place.key] ?? place.key} data-key={place.key} data-down={isDown} onpointerdown={onpress}>
  <clipPath id={clipId}><path d={upperLeftHalf} /></clipPath>
  <g transform={isDown ? `translate(0 ${travel})` : undefined}>
    <rect {...cap} fill={color.dark} />
    <rect {...cap} fill={color.light} clip-path="url(#{clipId})" />
    <rect
      x={cap.x + edgeWidth}
      y={cap.y + edgeWidth}
      width={cap.width - 2 * edgeWidth}
      height={cap.height - 2 * edgeWidth}
      rx={radius - edgeWidth / 2}
      fill={color.top}
    />
    <g class="label" transform="translate({place.x} {place.y})">
      <path d={label.lines} />
      {#each label.dots?.centers ?? [] as [x, y] (y)}
        <circle cx={x} cy={y} r={label.dots?.radius} />
      {/each}
    </g>
    {#if isDown}
      <rect {...cap} fill-opacity="0.18" />
    {/if}
  </g>
</g>

<style>
  [role='button'] {
    cursor: pointer;
  }

  .label path {
    fill: none;
    stroke: #26241f;
    stroke-width: 5;
    stroke-linecap: round;
    stroke-linejoin: round;
  }

  .label circle {
    fill: #26241f;
  }
</style>
