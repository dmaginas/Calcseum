<!--
  @component Only for the tests: the display of the HP-35 shows the character of the last computer key at all 15
  positions, which the calculator itself never does.
-->
<script lang="ts">
  import SevenSegmentDisplay from '../../models/hp-35/SevenSegmentDisplay.svelte';

  let text = $state('');

  export function pressComputerKey(event: KeyboardEvent): void {
    text = event.key.repeat(15);
  }

  export function releaseComputerKey(): void {}

  export function releaseHeldKeys(): void {}

  export function getEngineLine(): string {
    return '';
  }
</script>

<svg viewBox="0 0 1490 2470" data-text={text}>
  <rect width="1490" height="2470" fill="#100202" />
  <SevenSegmentDisplay {text} />
</svg>

<style>
  svg {
    display: block;
    width: 100%;
    height: 100%;
  }
</style>
