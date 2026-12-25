const lineWidth = 5;

// The middle of the lines of a digit that is 28 wide and 48 high from edge to edge.
const top = 211 + lineWidth / 2;
const bottom = 259 - lineWidth / 2;
const middle = (top + bottom) / 2;
const side = (28 - lineWidth) / 2;

const slant = Math.tan((5 * Math.PI) / 180);

/** The segments from the centre of the position: a to f clockwise from the top, g in the middle. */
const segments: Record<string, string> = {
  a: createLine(-side, top, side, top),
  b: createLine(side, top, side, middle),
  c: createLine(side, middle, side, bottom),
  d: createLine(side, bottom, -side, bottom),
  e: createLine(-side, bottom, -side, middle),
  f: createLine(-side, middle, -side, top),
  g: createLine(-side, middle, side, middle),
};

const litSegments: Partial<Record<string, string>> = {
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
  ' ': '',
};

/** The path of a character other than the decimal point, from the centre of its position. */
export function createCharacter(character: string): string {
  const lit = litSegments[character];
  if (lit === undefined) {
    throw new Error(`The display cannot show ${JSON.stringify(character)}.`);
  }

  return Array.from(lit, (segment) => segments[segment]).join(' ');
}

/** The digits lean to the right around their middle. */
function createLine(x1: number, y1: number, x2: number, y2: number): string {
  const lean = (x: number, y: number) => (x + (middle - y) * slant).toFixed(2);
  return `M ${lean(x1, y1)},${y1} L ${lean(x2, y2)},${y2}`;
}
