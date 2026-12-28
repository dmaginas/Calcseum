<!--
  @component A model from another server, in a frame of its own. Its code is foreign: the browser keeps it away from the
  page and the storage of Calcseum, and both sides only exchange messages.
-->
<script lang="ts">
  import { onMount } from 'svelte';
  import { type FileHolder, forgetFile, keepFile } from './kept-file';
  import {
    describeKey, isCalculatorKey, isForgetMessage, type ModelContent, readFileToSave, readMessage, version,
  } from './messages';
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

  /** Most choices get no file as an answer. After this time, the model can no longer use one for a download. */
  const longestAnswer = 5_000;

  /** A browser can read the file of a download some time after the click. */
  const downloadTime = 60_000;
  const origin = $derived(new URL(url).origin);

  /** Not there after this component was removed. */
  let frame: HTMLIFrameElement | undefined;
  let fileInput: HTMLInputElement;

  /** The entry for which the file selection was opened. */
  let fileEntry: Pick<MenuEntry, 'id' | 'file'> = { id: '' };

  /** Files for once that the model has not got yet. They exist only here, so they are gone with this component. */
  let filesForOnce: { id: string; file: File }[] = [];

  /** The times of the choices that the model can still answer with a file, the oldest first. */
  let openChoices: number[] = [];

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
    const entry = getMenu().find((entry) => entry.id === id);
    if (entry?.file) {
      openFileSelection(entry);
    } else {
      openChoices.push(performance.now());
      send('choose', { id });
    }
  }

  /** The browser allows it only directly after a click in this page, so the model cannot do it itself. */
  function openFileSelection(entry: MenuEntry): void {
    fileEntry = entry;
    fileInput.value = ''; // Else the browser does not report the same file again.
    fileInput.click();
  }

  function selectFile(): void {
    const file = fileInput.files?.[0];
    if (!file) {
      return;
    }

    if (fileEntry.file === 'once') {
      filesForOnce.push({ id: fileEntry.id, file });
      passFilesForOnce();
    } else {
      keepFile(holder, fileEntry.id, file);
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

  /** The kept file comes first, because the model can need it for the other ones. */
  async function passFilesForOnce(): Promise<void> {
    await holder.kept?.file;
    if (!isAsking) {
      for (const { id, file } of filesForOnce.splice(0)) {
        send('file', { id, file });
      }
    }
  }

  /** Whether the model may save a file now. Each choice of the user counts for one file. */
  function takeChoice(): boolean {
    const earliest = performance.now() - longestAnswer;
    openChoices = openChoices.filter((time) => time >= earliest);
    return openChoices.shift() !== undefined;
  }

  /** The type keeps the browser from showing the file, for example an HTML file with the rights of Calcseum. */
  function saveFile(file: File): void {
    const address = URL.createObjectURL(new File([file], file.name, { type: 'application/octet-stream' }));
    const link = document.createElement('a');
    link.href = address;
    link.download = file.name;
    link.click();
    setTimeout(() => URL.revokeObjectURL(address), downloadTime);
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

    const fileToSave = readFileToSave(event.data);
    if (fileToSave) {
      if (takeChoice()) {
        saveFile(fileToSave);
      }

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
      passFilesForOnce();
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
