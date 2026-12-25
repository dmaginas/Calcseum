import type { Box } from './drawing';

const spots = 4000;
const size = 4;

/** Small spots all over an area, as a path. The seed makes the drawing look the same each time. */
export function createGrain(seed: number, area: Box): string {
  const random = createRandom(seed);
  let path = '';
  for (let i = 0; i < spots; i++) {
    const x = area.x + random() * area.width;
    const y = area.y + random() * area.height;
    path += `M${x.toFixed(1)},${y.toFixed(1)}l${size},${(size / 3).toFixed(1)} ${(-size * 2 / 3).toFixed(1)},${(size * 2 / 3).toFixed(1)}z`;
  }

  return path;
}

/** The generator of Lehmer with the constants of Park and Miller; numbers from 0 to 1. */
function createRandom(seed: number): () => number {
  const modulus = 2 ** 31 - 1;
  let state = seed;
  return () => {
    state = (state * 48271) % modulus;
    return state / modulus;
  };
}
