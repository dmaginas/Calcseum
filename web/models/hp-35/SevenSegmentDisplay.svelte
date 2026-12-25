<!--
  @component The red digits: one character of the text for each of the 15 positions (hp35-look.md, Display digits).
  Unlit segments are invisible.
-->
<script lang="ts">
  import { createCharacter } from './segments';

  /** Empty while the display is dark */
  let { text }: { text: string } = $props();

  const firstCenterX = 337;
  const positionDistance = 61;
  const pointY = 255;
  const pointRadius = 5.5;
  const color = '#FF2A3C';
  const glowOpacity = 0.13;

  const positions = $derived(
    Array.from(text, (character, i) => ({
      x: firstCenterX + i * positionDistance,
      isPoint: character === '.',
      path: character === '.' ? '' : createCharacter(character),
    })),
  );
</script>

<g role="img" aria-label={text.trim()} pointer-events="none">
  {#each positions as { x, isPoint, path } (x)}
    <g transform="translate({x} 0)">
      {#if isPoint}
        <circle cy={pointY} r={pointRadius * 2} fill={color} fill-opacity={glowOpacity} />
        <circle cy={pointY} r={pointRadius} fill={color} />
      {:else if path}
        <g fill="none" stroke={color} stroke-linecap="round" stroke-linejoin="round">
          <path d={path} stroke-width="20" stroke-opacity={glowOpacity} />
          <path d={path} stroke-width="12" stroke-opacity={glowOpacity} />
          <path d={path} stroke-width="5" />
        </g>
      {/if}
    </g>
  {/each}
</g>
