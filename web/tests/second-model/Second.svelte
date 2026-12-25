<!-- @component A model only for the tests: it lists what the app passes on. -->
<script lang="ts">
  let calls: string[] = $state([]);

  /** It changes while the model runs, so the tests notice when the app reads it. */
  export function getEngineLine(): string {
    return `Engine after ${calls.length} calls`;
  }

  export function pressComputerKey(event: KeyboardEvent): void {
    calls.push(`+${event.key}`);
  }

  export function releaseComputerKey(event: KeyboardEvent): void {
    calls.push(`-${event.key}`);
  }

  export function releaseHeldKeys(): void {
    calls.push('release');
  }
</script>

<output>{calls.join(' ')}</output>
