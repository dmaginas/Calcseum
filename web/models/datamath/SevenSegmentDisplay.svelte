<!--
  @component The red digits in 9 positions (datamath-look.md, Display). A decimal point stands in the position of the
  digit before it. Unlit segments are invisible.
-->
<script lang="ts">
  import { createSegments } from './segments';

  let { text }: { text: string } = $props();

  const color = '#FF2A2A';
  const glowOpacity = 0.12;
  const pointRadius = 4;

  const { positions, points } = $derived(createSegments(text));
</script>

<g role="img" aria-label={text.trim()} pointer-events="none">
  {#each positions as { x, path } (x)}
    <g transform="translate({x} 0)" fill="none" stroke={color} stroke-linecap="round" stroke-linejoin="round">
      <path d={path} stroke-width="20" stroke-opacity={glowOpacity} />
      <path d={path} stroke-width="12" stroke-opacity={glowOpacity} />
      <path d={path} stroke-width="5" />
    </g>
  {/each}
  {#each points as point (point.x)}
    <circle cx={point.x} cy={point.y} r={pointRadius * 2} fill={color} fill-opacity={glowOpacity} />
    <circle cx={point.x} cy={point.y} r={pointRadius} fill={color} />
  {/each}
</g>
