<!-- @component A label made of paths, see labels.ts. -->
<script lang="ts">
  import type { LabelPath } from './labels';

  let { paths, color }: { paths: LabelPath[]; color: string } = $props();
</script>

<g stroke={color} stroke-linecap="round" stroke-linejoin="round">
  {#each paths as { d, transform, isFilled, strokeWidth }, i (i)}
    <path {d} {transform} fill={isFilled ? color : 'none'} stroke-width={strokeWidth} />
  {/each}
</g>
