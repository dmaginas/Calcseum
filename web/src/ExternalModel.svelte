<!--
  @component A model from another server, in a frame of its own. Its code is foreign: the browser keeps it away from the
  page and the storage of Calcseum, and both sides only exchange messages.
-->
<script lang="ts">
  import { onMount } from 'svelte';
  import { type FileHolder, forgetFile, keepFile } from './kept-file';
  import { describeKey, isCalculatorKey, isForgetMessage, type ModelContent, readMessage, version } from './messages';
  import type { MenuEntry, ModelOrigin } from './model';

  interface Props {
    name: string;
    url: string;

    /** The place for the file of this model. It stays when this component is removed. */
    holder: FileHolder;

    /** The model reported that it can be used. */
    onready: (origin: ModelOrigin) => void;

    /** The model did not report in time, or without its author or its version. Has no meaning after `onready`. */
    onfail: () => void;
  }

  let { name, url, holder, onready, onfail }: Props = $props();

  const longestWait = 10_000;
  const pause = 500;
  const origin = $derived(new URL(url).origin);

  /** Not there after this component was removed. */
  let frame: HTMLIFrameElement | undefined;
  let fileInput: HTMLInputElement;

  /** The entry for which the file selection was opened. */
  let fileEntry = '';

  /** Undefined until the model is ready. */
  let content: ModelContent | undefined = $state.raw();

  /** The page in the frame has loaded, but it has not answered yet. */
  let isAsking = false;

  onMount(() => {
    const timer = setTimeout(onfail, longestWait);

    // A page can begin to listen after it has loaded, for example if it loads its engine first.
    const repeater = setInterval(() => isAsking && post('start'), pause);
    return () => {
      clearTimeout(timer);
      clearInterval(repeater);
    };
  });

  function ask(): void {
    isAsking = true;
    post('start');
  }

  export function getEngineLine(): string | undefined {
    return content?.engineLine;
  }

  export function getMenu(): MenuEntry[] {
    return content?.menu ?? [];
  }

  export function chooseMenuEntry(id: string): void {
    if (getMenu().some((entry) => entry.id === id && entry.file)) {
      openFileSelection(id);
    } else {
      send('choose', { id });
    }
  }

  /** The browser allows it only directly after a click in this page, so the model cannot do it itself. */
  function openFileSelection(id: string): void {
    fileEntry = id;
    fileInput.value = ''; // Else the browser does not report the same file again.
    fileInput.click();
  }

  function selectFile(): void {
    const file = fileInput.files?.[0];
    if (file) {
      keepFile(holder, fileEntry, file);
      passFile();
    }
  }

  async function passFile(): Promise<void> {
    const { kept } = holder;
    if (!kept) {
      return;
    }

    const file = await kept.file;

    // Meanwhile the user can have selected another file. A page that is asked gets the file after its answer.
    if (kept === holder.kept && !isAsking) {
      send('file', { id: kept.id, file });
    }
  }

  export function pressComputerKey(event: KeyboardEvent): void {
    send('keydown', describeKey(event));
    if (content && isCalculatorKey(event)) {
      event.preventDefault();
    }
  }

  export function releaseComputerKey(event: KeyboardEvent): void {
    send('keyup', describeKey(event));
  }

  export function releaseHeldKeys(): void {
    send('release');
  }

  function send(type: string, more: object = {}): void {
    if (content) {
      post(type, more);
    }
  }

  /** The browser delivers it only to the server of the list, even if the frame shows another page meanwhile. */
  function post(type: string, more: object = {}): void {
    frame?.contentWindow?.postMessage({ calcseum: version, type, ...more }, origin);
  }

  function receive(event: MessageEvent): void {
    if (event.source !== frame?.contentWindow || event.origin !== origin) {
      return;
    }

    if (content && isForgetMessage(event.data)) {
      forgetFile(holder);
      return;
    }

    const message = readMessage(event.data);
    if (!message || (!content && message.type !== 'ready')) {
      return;
    }

    if (!content) {
      if (!message.origin) {
        onfail();
        return;
      }

      onready(message.origin);
    }

    content = message;
    if (isAsking && message.type === 'ready') {
      isAsking = false;
      passFile();
    }
  }
</script>

<svelte:window onmessage={receive} />

<!--
  "allow-same-origin" leaves the model its own storage. It is safe only because the list has no address of our origin.
  "autoplay" lets a model with sound be heard after a key or a click in our page. Else it needs a click into the frame first.
-->
<iframe
  bind:this={frame} title={name} src={url} sandbox="allow-scripts allow-same-origin" allow="autoplay" onload={ask}
></iframe>
<input bind:this={fileInput} type="file" hidden onchange={selectFile} />

<style>
  iframe {
    display: block;
    width: 100%;
    height: 100%;
    border: 0;
  }
</style>
