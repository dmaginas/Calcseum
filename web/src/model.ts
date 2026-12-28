import type { Component } from 'svelte';

/** What the app needs before it loads a model. */
export interface ModelInfo {
  /** The name in the menu and on the label. */
  name: string;

  /** The year or decade on the label. */
  year: string;
}

/** What each model says about where it comes from, for the label. */
export interface ModelOrigin {
  /** Who made the model, not the real calculator. */
  author: string;

  version: string;
}

/** The content of `model.json` in the folder of a built-in model. */
export type BuiltInInfo = ModelInfo & ModelOrigin;

/** An entry that a model adds to the menu. */
export interface MenuEntry {
  /** The app reports the choice with it. */
  id: string;
  text: string;

  /** Only for an entry that is turned on and off. */
  checked?: boolean | undefined;

  /**
   * Only for an external model: the choice opens the file selection, and the model gets the file instead of the choice.
   * With `true` the app keeps the file and passes it again later, with `'once'` it passes it one time and keeps nothing.
   */
  file?: true | 'once' | undefined;
}

/** What the component of a model offers to the app. The app passes on the computer keys of the whole window. */
export interface CalculatorView {
  /** A key goes down, or the system repeats it. The model prevents the default of the keys that it uses. */
  pressComputerKey(event: KeyboardEvent): void;

  releaseComputerKey(event: KeyboardEvent): void;

  /** Called when the page will not hear that a key goes up. */
  releaseHeldKeys(): void;

  /** What calculates at the moment, for a line in the menu. The app reads it when the menu opens. */
  getEngineLine(): string | undefined;

  /** Further entries for the menu. */
  getMenu?(): MenuEntry[];

  chooseMenuEntry?(id: string): void;
}

/** The default export of `index.ts` in the folder of a model. It is loaded when the user chooses the model. */
export interface ModelCode {
  /** Draws the calculator, switched on, into the whole area that it gets. */
  component: Component<any, CalculatorView>;

  /** What the component needs. Only an external model needs something. */
  props?: Record<string, unknown>;

  /**
   * Only for a model that has to be in the page before it can be used: it is hidden until this is resolved with its
   * origin. If this is rejected, the model could not be loaded.
   */
  ready?: Promise<ModelOrigin>;

  /** Only the proportions count for the app. */
  drawingSize: { width: number; height: number };

  /** The largest height in CSS pixels: the height at the start of the desktop app. */
  startHeight: number;
}

export interface Model extends ModelInfo {
  /** The author that the list names, for the menu. */
  author?: string | undefined;

  /** Only for a built-in model. An external one supplies it when it is ready. */
  origin?: ModelOrigin | undefined;

  /** The address of an external model. The other ones come from the site itself. */
  address?: string | undefined;

  /** The origin of a server of another operator. The app loads nothing from it before the user agrees. */
  foreignServer?: string | undefined;

  load(): Promise<ModelCode>;
}
