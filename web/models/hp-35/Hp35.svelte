<!-- @component The HP-35: passes keys and the computer keyboard to the engine and shows its display. -->
<script lang="ts">
  import { onDestroy } from 'svelte';
  import { Hp35Calculator } from './calculator';
  import CalculatorKey from './CalculatorKey.svelte';
  import CaseDrawing from './CaseDrawing.svelte';
  import { findCalculatorKey } from './computer-keyboard';
  import { drawingSize } from './drawing';
  import type { Hp35Key } from './key';
  import { keyPlaces } from './key-places';
  import PowerSwitch from './PowerSwitch.svelte';
  import SevenSegmentDisplay from './SevenSegmentDisplay.svelte';

  /** Every key darkens the display for a moment, in milliseconds; the original takes 30 to 65. */
  const keyPressDarkTime = 50;

  const blinkTime = 200;

  /** Undefined while the switch is OFF: the original loses its stack and memory. */
  let calculator: Hp35Calculator | undefined = $state.raw(new Hp35Calculator());

  let isDark = false;
  let display = $state(readDisplay());

  /** Ends the current phase of the display, dark or lit. */
  let timer: ReturnType<typeof setTimeout> | undefined;

  /** What holds which calculator key down: a mouse, a finger, or a computer key, also one without a calculator key. */
  let held: ReadonlyMap<string, Hp35Key | undefined> = $state.raw(new Map());

  const downKeys = $derived(new Set(held.values()));

  onDestroy(() => clearTimeout(timer));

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

  function pressByPointer(event: PointerEvent, key: Hp35Key): void {
    if (event.button === 0) {
      hold(identifyPointer(event), key);
    }
  }

  function hold(source: string, key: Hp35Key | undefined): void {
    held = new Map(held).set(source, key);
    if (key && calculator) {
      calculator.press(key);
      setDark(true);
      restartTimer(keyPressDarkTime);
    }
  }

  function release(source: string): void {
    if (held.has(source)) {
      held = new Map([...held].filter(([other]) => other !== source));
    }
  }

  function toggle(): void {
    clearTimeout(timer);
    calculator = calculator ? undefined : new Hp35Calculator();
    setDark(false);
  }

  function changeDisplayPhase(): void {
    setDark(!isDark);
    if (calculator?.isBlinking) {
      restartTimer(blinkTime);
    }
  }

  function restartTimer(time: number): void {
    clearTimeout(timer);
    timer = setTimeout(changeDisplayPhase, time);
  }

  function setDark(value: boolean): void {
    isDark = value;
    display = readDisplay();
  }

  /** Without power the display is dark too. */
  function readDisplay(): string {
    return isDark ? '' : (calculator?.display ?? '');
  }
</script>

<svelte:window
  onpointerup={(event) => release(identifyPointer(event))}
  onpointercancel={(event) => release(identifyPointer(event))}
/>

<svg viewBox="0 0 {drawingSize.width} {drawingSize.height}" role="group" aria-label="HP-35">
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
