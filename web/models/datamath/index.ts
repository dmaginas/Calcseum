import type { ModelCode } from '../../src/model';
import Datamath from './Datamath.svelte';
import { drawingSize } from './drawing';

/** The Texas Instruments Datamath II (TI-2500 II) from 1974. */
export default {
  component: Datamath,
  drawingSize,

  // The same scale as in the desktop app: 4.9 pixels for each millimetre.
  startHeight: 715,
} satisfies ModelCode;
