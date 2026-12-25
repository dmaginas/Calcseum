<!-- @component A key in its opening. It counts when it goes down, as in the desktop app. -->
<script lang="ts">
  import { deflate } from './drawing';
  import type { KeyColor, KeyPlace } from './key-places';
  import Label from './Label.svelte';
  import { createLabel } from './labels';

  interface Props {
    place: KeyPlace;
    isDown: boolean;
    onpress: (event: PointerEvent) => void;
  }

  let { place, isDown, onpress }: Props = $props();

  const openingRadius = 14;
  const capMargin = 8;
  const capRadius = 9;
  const frontHeight = 13;
  const travel = 6;
  const labelCapHeight = 42;

  const colors: Record<KeyColor, { top: string; topLight: string; front: string; label: string; reflection: number }> = {
    black: { top: '#141213', topLight: '#1D1A1B', front: '#060506', label: '#F2EFE2', reflection: 0.38 },
    grey: { top: '#5B5650', topLight: '#656059', front: '#302D29', label: '#F2EFE2', reflection: 0.42 },
    blue: { top: '#5DAAD2', topLight: '#66B2D9', front: '#32758F', label: '#F2EFE2', reflection: 0.6 },
    light: { top: '#EDE6D6', topLight: '#F3EDDF', front: '#AA9A81', label: '#4A443C', reflection: 0.9 },
  };

  const names: Partial<Record<string, string>> = {
    '.': 'decimal point', '+': 'plus', '−': 'minus', '×': 'times', '÷': 'divided by', 'π': 'pi', '↑': 'ENTER',
    'R↓': 'roll down', 'x⇄y': 'exchange x and y', 'x^y': 'x to the power of y', 'e^x': 'e to the power of x',
    '√x': 'square root', '1/x': 'reciprocal',
  };

  const color = $derived(colors[place.color]);
  const cap = $derived(deflate(place.opening, capMargin));
  const top = $derived({ x: cap.x + 3, y: cap.y + 2, width: cap.width - 6, height: cap.height - frontHeight - 2 });

  /** The light comes from the upper right: it shines in the lower and right edge of the top face. */
  const reflection = $derived.by(() => {
    const { x, y, width, height } = deflate(top, 4);
    const [right, bottom] = [x + width, y + height];
    return `M ${x + 10},${bottom} H ${right - 6} Q ${right},${bottom} ${right},${bottom - 6} V ${y + 8}`;
  });

  const label = $derived(
    place.hasLabelOnKey
      ? createLabel(place.label, place.x, top.y + top.height / 2 + labelCapHeight / 2, labelCapHeight)
      : [],
  );
  const gradientId = $derived(`hp35-key-${place.x}-${place.y}`);

  function touch(event: PointerEvent): void {
    if (event.pointerType === 'touch') {
      onpress(event);
    }
  }
</script>

<!-- Only for a finger, because the keys are small on a phone. The mouse needs the key itself. -->
<rect {...place.touchArea} data-part="touch-area" fill="transparent" onpointerdown={touch} role="presentation" />
<!-- The computer keyboard belongs to the window, so a key takes no focus. -->
<!-- svelte-ignore a11y_interactive_supports_focus -->
<g role="button" aria-label={names[place.key] ?? place.key} data-key={place.key} data-down={isDown} onpointerdown={onpress}>
  <linearGradient
    id={gradientId}
    gradientUnits="userSpaceOnUse"
    x1={top.x}
    y1={top.y}
    x2={top.x + top.width}
    y2={top.y + top.height}
  >
    <stop offset="0.55" stop-color={color.top} />
    <stop offset="1" stop-color={color.topLight} />
  </linearGradient>
  <rect {...place.opening} rx={openingRadius} fill="#0B0A09" stroke="#25221E" stroke-width="3" />
  <g transform={isDown ? `translate(0 ${travel})` : undefined}>
    <rect {...cap} rx={capRadius} fill={color.front} />
    <rect {...top} rx={capRadius} fill="url(#{gradientId})" />
    <path d={reflection} fill="none" stroke="#FFF" stroke-opacity={color.reflection} stroke-width="2.5" stroke-linecap="round" />
    <Label paths={label} color={color.label} />
    {#if isDown}
      <rect {...cap} rx={capRadius} fill-opacity="0.18" />
    {/if}
  </g>
</g>

<style>
  [role='button'] {
    cursor: pointer;
  }
</style>
