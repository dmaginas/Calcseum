import type { ModelCode } from '../../src/model';
import { drawingSize } from './drawing';
import Hp35 from './Hp35.svelte';

/** The HP-35 from 1972. */
export default {
  component: Hp35,
  drawingSize,

  // As in the desktop app
  startHeight: 760,
} satisfies ModelCode;
