<!-- @component The Datamath II: passes keys and the computer keyboard to the engine and shows its display. -->
<script lang="ts">
  import { DatamathCalculator } from './calculator';
  import CalculatorKey from './CalculatorKey.svelte';
  import CaseDrawing from './CaseDrawing.svelte';
  import { findCalculatorKey } from './computer-keyboard';
  import { drawingSize } from './drawing';
  import type { DatamathKey } from './key';
  import { keyPlaces } from './key-places';
  import PowerSwitch from './PowerSwitch.svelte';
  import SevenSegmentDisplay from './SevenSegmentDisplay.svelte';

  /** Undefined while the switch is OFF: the original loses its numbers. */
  let calculator: DatamathCalculator | undefined = $state.raw(new DatamathCalculator());

  /** Without power the display is dark. */
  let display = $state(readDisplay());

  /** What holds which calculator key down: a mouse, a finger, or a computer key, also one without a calculator key. */
  let held: ReadonlyMap<string, DatamathKey | undefined> = $state.raw(new Map());

  const downKeys = $derived(new Set(held.values()));

  export function getEngineLine(): string {
    return 'Simulator';
  }

  export function pressComputerKey(event: KeyboardEvent): void {
    const key = findCalculatorKey(event);

    // The system repeats a key that is held down. It counts once; that is our own choice.
    if (!event.repeat && !held.has(identifyKey(event))) {
      hold(identifyKey(event), key);
    }

    if (key) {
      event.preventDefault();
    }
  }

  export function releaseComputerKey(event: KeyboardEvent): void {
    if (event.key === 'Meta') {
      releaseHeldKeys(); // macOS does not report the other keys that go up while this one is down.
    } else {
      release(identifyKey(event));
    }
  }

  export function releaseHeldKeys(): void {
    held = new Map();
  }

  /** The place of the key stays the same when Shift changes meanwhile. Virtual keyboards have no places. */
  function identifyKey(event: KeyboardEvent): string {
    return `computer ${event.code || event.key}`;
  }

  function identifyPointer(event: PointerEvent): string {
    return `pointer ${event.pointerId}`;
  }

  function pressByPointer(event: PointerEvent, key: DatamathKey): void {
    if (event.button === 0) {
      hold(identifyPointer(event), key);
    }
  }

  function hold(source: string, key: DatamathKey | undefined): void {
    held = new Map(held).set(source, key);
    if (key) {
      calculator?.press(key);
      display = readDisplay();
    }
  }

  function release(source: string): void {
    if (held.has(source)) {
      held = new Map([...held].filter(([other]) => other !== source));
    }
  }

  function toggle(): void {
    calculator = calculator ? undefined : new DatamathCalculator();
    display = readDisplay();
  }

  function readDisplay(): string {
    return calculator?.display ?? '';
  }
</script>

<svelte:window
  onpointerup={(event) => release(identifyPointer(event))}
  onpointercancel={(event) => release(identifyPointer(event))}
/>

<svg viewBox="0 0 {drawingSize.width} {drawingSize.height}" role="group" aria-label="TI-Datamath">
  <CaseDrawing />
  <SevenSegmentDisplay text={display} />
  <PowerSwitch isOn={calculator !== undefined} ontoggle={toggle} />
  {#each keyPlaces as place (place.key)}
    <CalculatorKey {place} isDown={downKeys.has(place.key)} onpress={(event) => pressByPointer(event, place.key)} />
  {/each}
</svg>

<style>
  svg {
    display: block;
    width: 100%;
    height: 100%;
    touch-action: manipulation; /* Two quick taps do not zoom. */
    user-select: none;
    -webkit-user-select: none;
    -webkit-touch-callout: none;
    -webkit-tap-highlight-color: transparent;
  }
</style>
