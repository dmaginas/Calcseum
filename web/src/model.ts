import type { Component } from 'svelte';

/** What the app needs before it loads a model: the content of `model.json` in the folder of the model. */
export interface ModelInfo {
  /** The name in the menu and on the label. */
  name: string;

  /** The year or decade on the label. */
  year: string;
}

/** What the component of a model offers to the app. The app passes on the computer keys of the whole window. */
export interface CalculatorView {
  /** A key goes down, or the system repeats it. The model prevents the default of the keys that it uses. */
  pressComputerKey(event: KeyboardEvent): void;

  releaseComputerKey(event: KeyboardEvent): void;

  /** Called when the page will not hear that a key goes up. */
  releaseHeldKeys(): void;

  /** What calculates at the moment, for a line in the menu. The app reads it when the menu opens. */
  getEngineLine(): string;
}

/** The default export of `index.ts` in the folder of a model. It is loaded when the user chooses the model. */
export interface ModelCode {
  /** Draws the calculator, switched on, into the whole area that it gets. */
  component: Component<Record<string, never>, CalculatorView>;

  /** Only the proportions count for the app. */
  drawingSize: { width: number; height: number };

  /** The largest height in CSS pixels: the height at the start of the desktop app. */
  startHeight: number;
}

export interface Model extends ModelInfo {
  load(): Promise<ModelCode>;
}
