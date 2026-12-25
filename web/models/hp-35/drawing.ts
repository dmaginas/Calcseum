/** The size of the drawing area (hp35-look.md). The device is symmetric about its vertical middle. */
export const drawingSize = { width: 1490, height: 2470 };

export interface Box {
  x: number;
  y: number;
  width: number;
  height: number;
}

export function deflate({ x, y, width, height }: Box, distance: number): Box {
  return { x: x + distance, y: y + distance, width: width - 2 * distance, height: height - 2 * distance };
}
