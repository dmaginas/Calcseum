const firstCenterX = 223;
const positionDistance = 48;

// The middle of the lines, 5 wide, of a digit that is 25 wide and 40 high from edge to edge.
const top = 320.5;
const middle = 338;
const bottom = 355.5;
const side = 10;

const pointDistance = 17;
const pointY = 354;

/** The segments from the centre of the position: a to f clockwise from the top, g in the middle. */
const segments: Record<string, string> = {
  a: `M ${-side},${top} H ${side}`,
  b: `M ${side},${top} V ${middle}`,
  c: `M ${side},${middle} V ${bottom}`,
  d: `M ${side},${bottom} H ${-side}`,
  e: `M ${-side},${bottom} V ${middle}`,
  f: `M ${-side},${middle} V ${top}`,
  g: `M ${-side},${middle} H ${side}`,
};

const litSegments: Record<string, string> = {
  '0': 'abcdef',
  '1': 'bc',
  '2': 'abged',
  '3': 'abgcd',
  '4': 'fgbc',
  '5': 'afgcd',
  '6': 'afgedc',
  '7': 'abc',
  '8': 'abcdefg',
  '9': 'abcdfg',
  '-': 'g',
  C: 'ged', // The sign of an overflow is a low, square C (M p. 3).
  E: 'afged',
  ' ': '',
};

/** One position: the lit segments are one path, so that their glow does not add up where they meet. */
export interface Position {
  x: number;
  path: string;
}

/** The lit parts for a text of the engine, which has a decimal point after the digit in whose position it stands. */
export function createSegments(text: string): { positions: Position[]; points: { x: number; y: number }[] } {
  const positions: Position[] = [];
  const points: { x: number; y: number }[] = [];
  let x = firstCenterX - positionDistance;
  for (const character of text) {
    if (character === '.') {
      points.push({ x: x + pointDistance, y: pointY });
      continue;
    }

    x += positionDistance;
    const lit = litSegments[character];
    if (lit === undefined) {
      throw new Error(`The display cannot show the character "${character}".`);
    }

    if (lit) {
      positions.push({ x, path: Array.from(lit, (name) => segments[name]).join(' ') });
    }
  }

  return { positions, points };
}
