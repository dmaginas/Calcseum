<!-- @component Asks before anything is loaded from the server of another operator. -->
<script lang="ts">
  import { onMount } from 'svelte';

  interface Props {
    name: string;
    host: string;
    onanswer: (isAgreed: boolean) => void;
  }

  let { name, host, onanswer }: Props = $props();

  let dialog: HTMLDialogElement;

  onMount(() => dialog.showModal());
</script>

<!-- Escape closes it too, without a return value. -->
<dialog bind:this={dialog} aria-labelledby="notice" onclose={() => onanswer(dialog.returnValue === 'load')}>
  <form method="dialog">
    <p id="notice">
      {name} comes from another server: <strong>{host}</strong>. If you load it, this server sees your IP address.
      Calcseum remembers your choice for this server.
    </p>
    <!-- "Cancel" has the focus, so that an Enter key still held from the menu does not agree. -->
    <button value="load">Load</button>
    <!-- svelte-ignore a11y_autofocus -->
    <button value="cancel" autofocus>Cancel</button>
  </form>
</dialog>

<style>
  dialog {
    box-sizing: border-box;
    width: min(400px, 100vw - 32px);
    padding: 20px;
    border: 0;
    border-radius: 8px;
    background: #fff;
    color: inherit;
    box-shadow: 0 8px 32px rgb(40 44 52 / 28%);
  }

  dialog::backdrop {
    background: rgb(40 44 52 / 40%);
  }

  form {
    display: flex;
    flex-wrap: wrap;
    justify-content: end;
    gap: 8px;
  }

  p {
    width: 100%;
    margin: 0 0 12px;
    overflow-wrap: anywhere;
  }

  button {
    min-width: 96px;
    min-height: 44px;
    border: 1px solid #c9c7c2;
    border-radius: 8px;
    background: none;
    color: inherit;
    font: inherit;
    cursor: pointer;
  }

  button:hover {
    background: rgb(0 0 0 / 6%);
  }
</style>
