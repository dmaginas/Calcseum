import { expect, type Page, test } from '@playwright/test';
import { PNG } from 'pngjs';
import { type DatamathKey, datamathKeys } from './key';
import { click, display, drawing, expectDisplay, findKey, label, open, powerSwitch } from './page';

/** The size of the drawing in windows, and the drawing itself compared with the measurements in datamath-look.md. */

/** REQ-08, REQ-30, REQ-31 */
for (const [width, height, expected] of [[360, 640], [1024, 600], [1920, 1080, 715]] as const) {
  test(`the calculator and the label fit into ${width} × ${height}`, async ({ page }) => {
    await page.setViewportSize({ width, height });
    await open(page);

    const calculator = (await drawing(page).boundingBox())!;
    const card = (await label(page).locator('div').boundingBox())!;
    for (const box of [calculator, card]) {
      expect(box.x).toBeGreaterThanOrEqual(0);
      expect(box.y).toBeGreaterThanOrEqual(0);
      expect(box.x + box.width).toBeLessThanOrEqual(width);
      expect(box.y + box.height).toBeLessThanOrEqual(height);
    }

    expect(calculator.width / calculator.height).toBeCloseTo(830 / 1460, 2);
    expect(calculator.height).toBeGreaterThan(height * 0.6);
    expect(card.y).toBeGreaterThanOrEqual(calculator.y + calculator.height);
    if (expected) {
      expect(calculator.height).toBeCloseTo(expected, 1);
    }

    const size = await page.evaluate(() => {
      const { scrollWidth, scrollHeight } = document.documentElement;
      const { width, height } = document.querySelector('main')!.getBoundingClientRect();
      return { scrollWidth, scrollHeight, width, height };
    });
    expect(size).toEqual({ scrollWidth: width, scrollHeight: height, width, height });
  });
}

test.describe('drawing', () => {
  test.skip(({ browserName }) => browserName !== 'chromium', 'The pixels are compared only in Chromium');

  // The calculator is then 1460 pixels high, so that a pixel is a unit of the drawing.
  test.use({ viewport: { width: 900, height: 1588 } });
  test.beforeEach(async ({ page }) => {
    await open(page);
    await page.addStyleTag({ content: 'main { --start-height: 1460px !important; }' });
    expect(await drawing(page).boundingBox()).toEqual({ x: 35, y: 52, width: 830, height: 1460 });
  });

  test('keys are where the measurements say', async ({ page }) => {
    const columns = [200.5, 343.5, 486.5, 629.5];
    const rows: [number, number[], DatamathKey[]][] = [
      [653, columns, ['C', 'CE', '%', '÷']],
      [796.5, columns, ['7', '8', '9', '×']],
      [940, columns, ['4', '5', '6', '-']],
      [1083.5, columns, ['1', '2', '3', '+']],
      [1227, [236.5, 415, 593.5], ['0', '.', '=']],
    ];
    for (const [y, centers, keys] of rows) {
      for (const [i, key] of keys.entries()) {
        const cap = await findCap(page, key);
        expect(cap.width).toBeCloseTo(key === '0' || key === '=' ? 182 : 110, 1);
        expect(cap.height).toBeCloseTo(110, 1);
        expect(cap.x + cap.width / 2).toBeCloseTo(centers[i]!, 1);
        expect(cap.y + cap.height / 2).toBeCloseTo(y, 1);
      }
    }
  });

  test('the outline follows the measurements', async ({ page }) => {
    const { box, isInside } = await page.locator('#datamath-outline').evaluate((element) => {
      const path = element as unknown as SVGPathElement;
      const { x, y, width, height } = path.getBBox();
      const contains = (x: number, y: number) => path.isPointInFill(new DOMPoint(x, y));
      const isInside = [[300, 50], [800, 35], [1000, 35]].map(([y, left]) =>
        [left! + 2, left! - 2, 830 - left! - 2, 830 - left! + 2].map((x) => contains(x, y!)),
      );
      return { box: [x, y, x + width, y + height], isInside };
    });
    [35, 35, 795, 1425].forEach((expected, i) => expect(Math.abs(box[i]! - expected)).toBeLessThan(1));
    expect(isInside).toEqual(Array(3).fill([true, false, true, false]));
  });

  test('each part has its colour', async ({ page }) => {
    const frame = await Frame.of(page);
    const parts: [string, number, number, string][] = [
      ['case', 415, 150, '#B8A078'],
      ['light rim', 415, 1355, '#C5AC80'],
      ['front edge', 415, 1400, '#A38D68'],
      ['red window', 160, 334, '#3A0A10'],
      ['recess', 415, 410, '#0A0808'],
      ['name strip', 550, 500, '#1D1D1C'],
      ['key panel', 415, 1320, '#252523'],
    ];
    for (const [name, x, y, color] of parts) {
      expectColor(name, color, frame.at(x, y));
    }

    // The case is darker towards both sides, the rim lighter at the top.
    expect(frame.at(48, 900)[0]).toBeLessThan(0xb8 - 15);
    expect(frame.at(782, 900)[0]).toBeLessThan(0xb8 - 15);
    expect(frame.at(415, 280)[0]).toBeGreaterThan(0xc5 + 15);
  });

  test('each key has its colours', async ({ page }) => {
    const frame = await Frame.of(page);
    const beige = ['#C3AE85', '#D8C7A2', '#9C875F'] as const;
    const white = ['#ECE7DE', '#FFFFFF', '#B9B4AA'] as const;
    const orange = ['#FF7A1E', '#FFA04F', '#C95A0C'] as const;
    for (const key of datamathKeys) {
      const [top, light, dark] = /[\d.]/.test(key) ? white : key === '=' ? orange : beige;
      const cap = await findCap(page, key);
      const [right, bottom] = [cap.x + cap.width, cap.y + cap.height];
      expectColor(`${key}, top`, top, frame.at(cap.x + 15, bottom - 15)); // Beside the label
      expectColor(`${key}, upper edge`, light, frame.at(cap.x + 40, cap.y + 2));
      expectColor(`${key}, left edge`, light, frame.at(cap.x + 2, cap.y + 40));
      expectColor(`${key}, lower edge`, dark, frame.at(cap.x + 40, bottom - 2));
      expectColor(`${key}, right edge`, dark, frame.at(right - 2, cap.y + 40));
    }
  });

  test('the name strip has its labels', async ({ page }) => {
    const frame = await Frame.of(page);
    const isLight = ([red]: Color) => red > 120;

    // Between the lines of the strip
    const name = frame.find(180, 455, 560, 551, isLight);
    expect(Math.abs(name.left - 229)).toBeLessThanOrEqual(1);
    expect(Math.abs(name.top - 497)).toBeLessThanOrEqual(1);
    expect(Math.abs(name.bottom - 530)).toBeLessThanOrEqual(1);

    const two = frame.find(560, 455, 700, 551, isLight);
    expect(Math.abs(two.left - 648)).toBeLessThanOrEqual(1);
    expect(Math.abs(two.right - 676)).toBeLessThanOrEqual(1);
    expect(Math.abs(two.top - 497)).toBeLessThanOrEqual(1);
    expect(Math.abs(two.bottom - 530)).toBeLessThanOrEqual(1);
  });

  /** Width and height; those of C and % are measured in the scan S. */
  const labels: [DatamathKey, number, number?][] = [
    ['0', 36, 40], ['1', 22, 40], ['2', 30, 40], ['3', 32, 40], ['4', 33, 40],
    ['5', 30, 40], ['6', 33, 40], ['7', 30, 40], ['8', 32, 40], ['9', 33, 40],
    ['C', 30, 40], ['CE', 68, 40], ['%', 39, 40], ['÷', 38], ['×', 31, 31],
    ['-', 38, 5], ['+', 38], ['=', 38, 22], ['.', 13, 13],
  ];

  test('each label has its size and is in the centre of its key', async ({ page }) => {
    const frame = await Frame.of(page);
    for (const [key, width, height] of labels) {
      const cap = await findCap(page, key);
      const [right, bottom] = [cap.x + cap.width, cap.y + cap.height];
      const label = frame.find(cap.x + 6, cap.y + 6, right - 6, bottom - 6, ([red]) => red < 110);
      const near = (actual: number, expected: number) => expect(Math.abs(actual - expected), key).toBeLessThanOrEqual(2);
      near(label.right - label.left, width);
      near((label.left + label.right) / 2, cap.x + cap.width / 2);
      near((label.top + label.bottom) / 2, cap.y + cap.height / 2);
      if (height !== undefined) {
        near(label.bottom - label.top, height);
      }
    }
  });

  test('a pressed key looks pressed', async ({ page }) => {
    const free = [160, 830] as const; // On the key 7, beside its label
    const above = [200, 743] as const; // The upper edge of the key 7, which moves down
    const before = await Frame.of(page);
    const presses: [() => Promise<void>, () => Promise<void>][] = [
      [() => page.keyboard.down('7'), () => page.keyboard.up('7')],
      [() => page.mouse.down(), () => page.mouse.up()],
    ];
    await findKey(page, '7').hover();
    for (const [press, release] of presses) {
      await press();
      const down = await Frame.of(page);
      expect(down.at(...free)[0]).toBeLessThan(before.at(...free)[0] - 20);
      expect(down.at(...above)[0]).toBeLessThan(80);

      await release();
      const after = await Frame.of(page);
      expect(after.at(...free)).toEqual(before.at(...free));
      expect(after.at(...above)).toEqual(before.at(...above));
    }
  });

  test('the switch is in its slot and shows its state', async ({ page }) => {
    const on = await Frame.of(page);
    const inside = [[67, 200], [88, 200], [78, 111], [78, 228]] as const;
    const outside = [[64, 200], [91, 200], [78, 108], [78, 231]] as const;
    inside.forEach(([x, y]) => expect(on.at(x, y)[0]).toBeLessThan(50));
    outside.forEach(([x, y]) => expect(on.at(x, y)[0]).toBeGreaterThan(100));
    expect(on.at(78, 140)[0]).toBeGreaterThan(100);
    expect(on.at(78, 200)[0]).toBeLessThan(50);

    await powerSwitch(page).click();
    const off = await Frame.of(page);
    expect(off.at(78, 140)[0]).toBeLessThan(50);
    expect(off.at(78, 200)[0]).toBeGreaterThan(100);
  });

  /**
   * a at the top, b and c on the right, d at the bottom, e and f on the left, g in the middle (datamath-look.md,
   * Display). C is the sign of an overflow (M p. 3) and E that of a negative one (T).
   */
  const segments: Record<string, string> = {
    '0': 'abcdef', '1': 'bc', '2': 'abdeg', '3': 'abcdg', '4': 'bcfg', '5': 'acdfg', '6': 'acdefg', '7': 'abc',
    '8': 'abcdefg', '9': 'abcdfg', '-': 'g', C: 'deg', E: 'adefg', ' ': '',
  };

  test('each digit lights its segments at each place, and nothing else is lit', async ({ page }) => {
    const digits = '1234567890';
    const seen = new Set<string>();
    for (let i = 0; i < 10; i++) {
      const number = (digits + digits).slice(i, i + 8);
      const keys = number.startsWith('0') ? `.${number.slice(1)}` : number;
      await click(page, 'C');
      await page.keyboard.type(keys);
      const text = number.startsWith('0') ? `0.${number.slice(1)}` : `${number}.`;
      await expectDisplay(page, text);
      expect(readSegments(await Frame.of(page))).toEqual(createExpected(text.padStart(10)));
      Array.from(number, (digit, place) => seen.add(`${digit} at ${place}`));
    }

    expect(seen.size).toBe(80);
  });

  test('signs light their segments', async ({ page }) => {
    // Displays: T, and M p. 3 for the place of the signs.
    const cases: [string, string][] = [
      ['-5=', '       -5.'],
      ['-12345678=', '-12345678.'],
      ['1/0=', 'C       0.'],
      ['-99999999-1=', 'E1.0000000'],
    ];
    for (const [keys, text] of cases) {
      await click(page, 'C');
      await page.keyboard.type(keys);
      await expect(display(page)).toHaveAttribute('aria-label', text.trim());
      expect(readSegments(await Frame.of(page))).toEqual(createExpected(text));
    }
  });

  test('a dark display has no lit segment', async ({ page }) => {
    await click(page, '5');
    const isLit = async () => (await Frame.of(page)).contains(170, 300, 660, 370, ([red]) => red > 0x3a + 5);
    expect(await isLit()).toBe(true);
    await powerSwitch(page).click();
    expect(await isLit()).toBe(false);
    await click(page, '7');
    expect(await isLit()).toBe(false);
  });

  function createExpected(text: string): string[] {
    const places: string[] = [];
    for (const character of text) {
      if (character === '.') {
        places.push(`${places.pop()}.`);
      } else {
        places.push(segments[character]!);
      }
    }

    return places;
  }

  /** The lit ones, at the middle of each segment: a digit is 25 wide and 40 high from y 318, upright. */
  function readSegments(frame: Frame): string[] {
    return Array.from({ length: 9 }, (_, place) => {
      const x = 223 + 48 * place;
      const points: [string, number, number][] = [
        ['a', x, 320.5], ['b', x + 10, 329], ['c', x + 10, 346.5], ['d', x, 355.5],
        ['e', x - 10, 346.5], ['f', x - 10, 329], ['g', x, 338], ['.', x + 17, 354],
      ];
      return points
        .filter(([, x, y]) => frame.at(x, y)[0] > 200) // The glow is much darker.
        .map(([name]) => name)
        .join('');
    });
  }
});

/** The place of the top of a key in the drawing. */
async function findCap(page: Page, key: DatamathKey) {
  const cap = (await findKey(page, key).locator('rect').first().boundingBox())!;
  return { ...cap, x: cap.x - 35, y: cap.y - 52 };
}

function expectColor(name: string, expected: string, actual: Color): void {
  const parts = [1, 3, 5].map((start) => parseInt(expected.slice(start, start + 2), 16));
  const isNear = parts.every((part, i) => Math.abs(part - actual[i]!) <= 2);
  expect(isNear, `${name}: ${actual} instead of ${parts}`).toBe(true);
}

type Color = [red: number, green: number, blue: number];

/** The pixels of the drawing. */
class Frame {
  readonly #image: PNG;

  private constructor(image: PNG) {
    this.#image = image;
  }

  static async of(page: Page): Promise<Frame> {
    return new Frame(PNG.sync.read(await page.screenshot({ clip: { x: 35, y: 52, width: 830, height: 1460 } })));
  }

  at(x: number, y: number): Color {
    const start = (Math.floor(y) * this.#image.width + Math.floor(x)) * 4;
    const { data } = this.#image;
    return [data[start]!, data[start + 1]!, data[start + 2]!];
  }

  contains(left: number, top: number, right: number, bottom: number, fits: (color: Color) => boolean): boolean {
    return this.find(left, top, right, bottom, fits).left < Infinity;
  }

  /** The smallest box around all pixels that fit. */
  find(left: number, top: number, right: number, bottom: number, fits: (color: Color) => boolean) {
    const box = { left: Infinity, top: Infinity, right: -Infinity, bottom: -Infinity };
    for (let y = Math.ceil(top); y < bottom; y++) {
      for (let x = Math.ceil(left); x < right; x++) {
        if (fits(this.at(x, y))) {
          box.left = Math.min(box.left, x);
          box.top = Math.min(box.top, y);
          box.right = Math.max(box.right, x + 1);
          box.bottom = Math.max(box.bottom, y + 1);
        }
      }
    }

    return box;
  }
}
