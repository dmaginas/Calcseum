import { arimo } from './arimo.glyphs';
import { tinos } from './tinos.glyphs';

/** A path of a label. A letter is filled and can have an outline; a sign has only lines. */
export interface LabelPath {
  d: string;
  transform: string;
  isFilled: boolean;

  /** In the units of the path */
  strokeWidth: number;
}

// Heights of the capital letters and of the letter x in relation to the font size.
const sansCapHeight = 0.688;
const serifXHeight = 0.459;

const raisedScale = 0.72;
const raise = 24;

// Capitals are narrower on the original than in the font, and small letters are larger and wider apart.
const capitalWidth = 0.9;
const smallLetterScale = 1.06;
const smallLetterSpacing = 6;
const letterSpacing = 2;

/** All measures of a label belong to capitals of this height. */
const unitCapHeight = 35;

/** The sans letters on the panel are a little heavier than the font, so they get an outline. */
export const panelOutline = 0.8;

const serifOutline = 1.2;
const signLineWidth = 4.5;

/** Signs made of lines; the baseline is at y = 0. */
const signs: Partial<Record<string, { width: number; lines: string }>> = {
  '−': { width: 38, lines: 'M 2,-17.5 H 36' },
  '+': { width: 38, lines: 'M 2,-17.5 H 36 M 19,-34.5 V -0.5' },
  '×': { width: 38, lines: 'M 5,-31.5 L 33,-3.5 M 33,-31.5 L 5,-3.5' },
  '÷': {
    width: 38,
    lines: 'M 2,-17.5 H 36 M 18,-31 a 1,1 0 1 0 2,0 a 1,1 0 1 0 -2,0 M 18,-4 a 1,1 0 1 0 2,0 a 1,1 0 1 0 -2,0',
  },
  '.': { width: 10, lines: 'M 4,-17.5 a 1,1 0 1 0 2,0 a 1,1 0 1 0 -2,0' },
  '↑': { width: 32, lines: 'M 17,-1 V -34 M 5,-19 Q 14,-24 17,-34 Q 20,-24 29,-19' },
  '↓': { width: 26, lines: 'M 14,-35 V -2 M 6,-13 L 14,-2 L 22,-13' },
  '⇄': { width: 34, lines: 'M 6,-27 H 28 M 20,-34 L 28,-27 L 20,-20 M 28,-9 H 6 M 14,-16 L 6,-9 L 14,-2' },
  '√': { width: 32, lines: 'M 2,-23 L 9,-27 L 18,-1 L 29,-47' },
};

/**
 * Creates the label of a key with its centre at `centerX` on the baseline. The letters x, y, e, and π belong to a
 * formula and are italic serifs; `^` raises the character after it. Arrows, operation signs, and the root are lines.
 */
export function createLabel(
  label: string, centerX: number, baseline: number, capHeight: number, sansOutline = 0,
): LabelPath[] {
  const parts = Array.from(label.matchAll(/(\^?)(.)/gu), ([, mark, character]) =>
    createPart(character!, mark !== '', sansOutline));
  const width = parts.reduce((sum, part) => sum + part.width, 0);
  const scale = capHeight / unitCapHeight;
  const place = `translate(${centerX - (width * scale) / 2} ${baseline}) scale(${scale})`;

  const paths: LabelPath[] = [];
  let x = 0;
  for (const part of parts) {
    // The bar of the root covers the rest of the label.
    const d = part.isRoot ? `${part.path.d} H ${width - x + 10}` : part.path.d;
    paths.push({ ...part.path, d, transform: `${place} translate(${x} 0) ${part.path.transform}` });
    x += part.width;
  }

  return paths;
}

/** Creates a text with a fixed distance between the letters, as on the name plate. */
export function createSpacedText(
  text: string, left: number, distance: number, baseline: number, capHeight: number, outline = 0,
): LabelPath[] {
  return Array.from(text, (character, i) => {
    const letter = createLetter(arimo, character, capHeight / sansCapHeight, 1, outline);
    const place = `translate(${left + i * distance - letter.width / 2} ${baseline})`;
    return { ...letter.path, transform: `${place} ${letter.path.transform}` };
  });
}

function createPart(character: string, isRaised: boolean, sansOutline: number) {
  const sign = signs[character];
  if (sign) {
    const path = { d: sign.lines, transform: '', isFilled: false, strokeWidth: signLineWidth };
    return { width: sign.width, path, isRoot: character === '√' };
  }

  const isFormula = 'xyeπ'.includes(character);
  const isSmall = !isFormula && /[a-z]/.test(character);
  const size =
    (isFormula ? 31 / serifXHeight : unitCapHeight / sansCapHeight) *
    (isSmall ? smallLetterScale : 1) *
    (isRaised ? raisedScale : 1);
  const spacing = isSmall ? smallLetterSpacing : letterSpacing;
  const letter = createLetter(
    isFormula ? tinos : arimo, character, size, /[A-Z]/.test(character) ? capitalWidth : 1, isFormula ? serifOutline : sansOutline,
  );
  const transform = `translate(${spacing / 2} ${isRaised ? -raise : 0}) ${letter.path.transform}`;
  return { width: letter.width + spacing, path: { ...letter.path, transform }, isRoot: false };
}

function createLetter(
  font: typeof arimo | typeof tinos, character: string, size: number, widthScale: number, outline: number,
) {
  const glyph = (font.glyphs as Partial<Record<string, { width: number; path: string }>>)[character];
  if (!glyph) {
    throw new Error(`The letter ${character} is missing. Add it in scripts/extract-glyphs.py.`);
  }

  const scale = size / font.unitsPerEm;
  const path = { d: glyph.path, transform: `scale(${scale * widthScale} ${scale})`, isFilled: true, strokeWidth: outline / scale };
  return { width: glyph.width * scale * widthScale, path };
}
