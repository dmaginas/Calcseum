import { expect, type Locator, type Page, test } from '@playwright/test';
import { PNG } from 'pngjs';
import type { Hp35Key } from './key';
import { click, display, drawing, expectDisplay, findKey, label, measuredRows, open, powerSwitch } from './page';

/** The size of the drawing in windows, and the drawing itself compared with the measurements in hp35-look.md. */

/** REQ-08, REQ-30, REQ-31 */
for (const [width, height, expected] of [[360, 640], [1024, 600], [1920, 1080, 760]] as const) {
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

    expect(calculator.width / calculator.height).toBeCloseTo(1490 / 2470, 2);
    expect(calculator.height).toBeGreaterThan(height * 0.6);
    expect(card.y).toBeGreaterThanOrEqual(calculator.y + calculator.height);
    await expect(label(page)).toHaveText(/HP-35\s*1972/);
    if (expected) {
      expect(calculator.height).toBeCloseTo(expected, 1);
    }

    const size = await page.evaluate(() => {
      const { scrollWidth, scrollHeight } = document.documentElement;
      return { scrollWidth, scrollHeight };
    });
    expect(size).toEqual({ scrollWidth: width, scrollHeight: height });
  });
}

test.describe('drawing', () => {
  test.skip(({ browserName }) => browserName !== 'chromium', 'The pixels are compared only in Chromium');

  // The calculator is then 2470 pixels high, so that a pixel is a unit of the drawing.
  test.use({ viewport: { width: 1560, height: 2598 } });

  async function openAtDrawingSize(page: Page): Promise<void> {
    await open(page);
    await enlarge(page);
    expect(await drawing(page).boundingBox()).toEqual({ x: 35, y: 52, width: 1490, height: 2470 });
  }

  const enlarge = (page: Page) => page.addStyleTag({ content: 'main { --start-height: 2470px !important; }' });

  test('the keys are where the measurements say', async ({ page }) => {
    await openAtDrawingSize(page);
    let count = 0;
    for (const { y, keys } of measuredRows) {
      for (const [key, x, width] of keys) {
        const opening = await findOpening(page, key);
        expect(opening.x + opening.width / 2, key).toBeCloseTo(x, 1);
        expect(opening.y + opening.height / 2, key).toBeCloseTo(y, 1);
        expect(opening.width, key).toBeCloseTo(width, 1);
        expect(opening.height, key).toBeCloseTo(100, 1);
        count++;
      }
    }

    expect(count).toBe(35);
    await expect(page.locator('[data-key]')).toHaveCount(35);
  });

  test('the areas for a finger do not overlap', async ({ page }) => {
    await openAtDrawingSize(page);
    const boxes = await page.locator('[data-part=touch-area]').evaluateAll((areas) =>
      areas.map((area) => (area as SVGGraphicsElement).getBBox()).map(({ x, y, width, height }) => ({ x, y, width, height })));
    expect(boxes).toHaveLength(36);
    boxes.forEach((a, i) => boxes.slice(i + 1).forEach((b) => {
      const isApart = a.x + a.width <= b.x + 0.01 || b.x + b.width <= a.x + 0.01 ||
        a.y + a.height <= b.y + 0.01 || b.y + b.height <= a.y + 0.01;
      expect(isApart, JSON.stringify([a, b])).toBe(true);
    }));
  });

  /** hp35-look.md, Drawing area: the left edge at some heights; the right one is symmetric. */
  test('the outline follows the measurements', async ({ page }) => {
    await openAtDrawingSize(page);
    const { box, isInside } = await page.locator('#hp35-outline').evaluate((element) => {
      const path = element as unknown as SVGPathElement;
      const { x, y, width, height } = path.getBBox();
      const contains = (x: number, y: number) => path.isPointInFill(new DOMPoint(x, y));
      const isInside = [[150, 160], [600, 120], [1500, 95], [2000, 95]].map(([y, left]) =>
        [left! + 2, left! - 2, 1490 - left! - 2, 1490 - left! + 2].map((x) => contains(x, y!)));
      return { box: [x, y, x + width, y + height], isInside };
    });
    [95, 62, 1395, 2400].forEach((expected, i) => expect(Math.abs(box[i]! - expected)).toBeLessThan(1));
    expect(isInside).toEqual(Array(4).fill([true, false, true, false]));
  });

  /** hp35-look.md, Colours */
  test('each part has its colour', async ({ page }) => {
    await openAtDrawingSize(page);
    const frame = await Frame.of(page);
    const parts: [string, number, number, string][] = [
      ['case', 180, 160, '#32312D'],
      ['rim', 185, 700, '#1E1B18'],
      ['display window', 745, 135, '#2B1919'],
      ['display window, below', 745, 355, '#2B1919'],
      ['dark pane', 745, 300, '#100202'],
      ['name plate', 1000, 2350, '#141316'],
    ];
    for (const [name, x, y, color] of parts) {
      expectColor(name, color, frame.at(x, y));
    }

    // Between the spots of the grain, the panel has its colour; most of it is free.
    const panel = parseColor('#3B3731');
    let free = 0;
    for (let x = 600; x < 700; x++) {
      for (let y = 1400; y < 1440; y++) {
        free += frame.at(x, y).every((part, i) => part === panel[i]) ? 1 : 0;
      }
    }

    expect(free).toBeGreaterThan(4000 * 0.8);
    expect(free).toBeLessThan(4000);

    // Silver: the bar is as wide as the window, and the frame stands around the keys and the plate.
    const isSilver = ([red, green, blue]: Color) => red >= 0x8b && green >= 0x83 && blue >= 0x73 && blue < red;
    for (const [x, y] of [[235, 406], [745, 406], [1255, 406], [745, 430], [745, 2370], [204, 1400], [1286, 1400]] as const) {
      expect(isSilver(frame.at(x, y)), `silver at ${x}, ${y}`).toBe(true);
    }

    for (const [x, y] of [[745, 389], [745, 422.5], [745, 442], [745, 2358], [745, 2380]] as const) {
      expect(isSilver(frame.at(x, y)), `no silver at ${x}, ${y}`).toBe(false);
    }
  });

  test('each key has its colours', async ({ page }) => {
    await openAtDrawingSize(page);
    const frame = await Frame.of(page);
    const colors = {
      black: ['#141213', '#060506'],
      grey: ['#5B5650', '#302D29'],
      blue: ['#5DAAD2', '#32758F'],
      light: ['#EDE6D6', '#AA9A81'],
    } as const;
    const find = (key: Hp35Key): keyof typeof colors => {
      if (/^[\d.π]$/.test(key)) {
        return 'light';
      }

      if (['arc', 'sin', 'cos', 'tan'].includes(key)) {
        return 'grey';
      }

      return ['CLR', '↑', 'CHS', 'EEX', 'CLx', '−', '+', '×', '÷'].includes(key) ? 'blue' : 'black';
    };
    for (const { keys } of measuredRows) {
      for (const [key] of keys) {
        const [top, edge] = colors[find(key)];
        const { x, y, width, height } = await findOpening(page, key);
        expectColor(`${key}, opening`, '#0B0A09', frame.at(x + 4, y + height / 2));
        expectColor(`${key}, top`, top, frame.at(x + 18, y + 18));
        expectColor(`${key}, lower edge`, edge, frame.at(x + width / 2, y + height - 12));
      }
    }
  });

  /** hp35-look.md, Keys and Switch: the baseline is 16 above the opening, and capitals are 35 high. */
  test('the labels on the panel have their place and height', async ({ page }) => {
    await openAtDrawingSize(page);
    const frame = await Frame.of(page);
    const isLight = ([red]: Color) => red > 150;
    const near = (name: string, actual: number, expected: number, limit = 2) =>
      expect(Math.abs(actual - expected), `${name}: ${actual} instead of ${expected}`).toBeLessThanOrEqual(limit);

    for (const { y, keys } of measuredRows.slice(0, 4)) {
      for (const [key, x] of keys.filter(([key]) => key !== '↑')) {
        const box = frame.find(x - 85, y - 125, x + 85, y - 53, isLight);
        near(`${key}, middle`, (box.left + box.right) / 2, x, 7); // The bar of the root reaches further right.
        if (['CLR', 'STO', 'RCL', 'CHS', 'EEX'].includes(key)) {
          near(`${key}, baseline`, box.bottom, y - 66);
          near(`${key}, height`, box.bottom - box.top, 35, 3);
        }
      }
    }

    const off = frame.find(290, 480, 388, 550, isLight);
    near('OFF, right', off.right, 375, 3);
    near('OFF, baseline', off.bottom, 523);
    near('OFF, height', off.bottom - off.top, 24, 3);
    const on = frame.find(549, 480, 640, 550, isLight);
    near('ON, left', on.left, 552, 4);
    near('ON, baseline', on.bottom, 523);
  });

  test('the labels on the keys are in their middle', async ({ page }) => {
    await openAtDrawingSize(page);
    const frame = await Frame.of(page);
    const onKeys = measuredRows.flatMap(({ keys }) => keys).filter(([key]) => /^[\d.π↑−+×÷]$/.test(key));
    expect(onKeys).toHaveLength(17);
    for (const [key, x] of onKeys) {
      const opening = await findOpening(page, key);
      const isDark = ([red]: Color) => red < 130;
      const isLight = ([red]: Color) => red > 200;
      const label = frame.find(
        opening.x + 18, opening.y + 14, opening.x + opening.width - 22, opening.y + 69, /[\d.π]/.test(key) ? isDark : isLight);
      expect(Math.abs((label.left + label.right) / 2 - x), key).toBeLessThanOrEqual(5);
      if (/\d/.test(key)) {
        expect(Math.abs(label.bottom - label.top - 42), key).toBeLessThanOrEqual(3);
      }
    }
  });

  /** hp35-look.md, Colours */
  test('the labels and the lit segments have their colours', async ({ page }) => {
    await openAtDrawingSize(page);
    const frame = await Frame.of(page);
    const isLight = ([red]: Color) => red > 150;
    const isDark = ([red]: Color) => red < 130;

    expectColor('OFF', '#E6DFC4', frame.findStroke(290, 480, 388, 550, isLight));
    expectColor('ON', '#E6DFC4', frame.findStroke(549, 480, 640, 550, isLight));
    for (const { y, keys } of measuredRows) {
      for (const [key, x, width] of keys) {
        if (y <= 1300 && key !== '↑') {
          expectColor(`${key}, label`, '#E6DFC4', frame.findStroke(x - 85, y - 125, x + 85, y - 53, isLight));
        } else {
          const [color, isInk] = /^[\d.π]$/.test(key) ? ['#4A443C', isDark] as const : ['#F2EFE2', isLight] as const;
          const [left, right] = [x - width / 2 + 18, x + width / 2 - 22];
          expectColor(`${key}, label`, color, frame.findStroke(left, y - 36, right, y + 19, isInk));
        }
      }
    }

    // The zero and the point after switching on
    for (const [name, x, y] of [['a', 398, 213], ['d', 398, 256], ['b', 410, 224], ['e', 385, 245], ['.', 459, 255]] as const) {
      expectColor(`segment ${name}`, '#FF2A3C', frame.at(x, y));
    }
  });

  /** INV-1: `CALCSEUM 35` and nothing else */
  test('the name plate has ten letters', async ({ page }) => {
    await openAtDrawingSize(page);
    const frame = await Frame.of(page);
    const isLight = ([red]: Color) => red > 100;
    const starts: number[] = [];
    for (let x = 235; x < 1255; x++) {
      const isLetter = (x: number) => frame.contains(x, 2300, x + 1, 2360, isLight);
      if (isLetter(x) && !isLetter(x - 1)) {
        starts.push(x);
      }
    }

    expect(starts).toHaveLength('CALCSEUM35'.length);
  });

  test('a pressed key looks pressed', async ({ page }) => {
    await openAtDrawingSize(page);
    const free = [500, 1490] as const; // On the key 7, beside its label
    const above = [555, 1469] as const; // The upper edge of the key 7, which moves down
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

  /** hp35-look.md, Switch: the slot is empty and dark beside the slider. */
  test('the switch is in its slot and shows its state', async ({ page }) => {
    await openAtDrawingSize(page);
    const readSlot = async () => {
      const frame = await Frame.of(page);
      return [400, 415, 430, 508, 522, 537].map((x) => frame.find(x - 6, 495, x + 6, 530, ([red]) => red > 0x15).left < Infinity);
    };
    expect(await readSlot()).toEqual([false, false, false, true, true, true]);
    await powerSwitch(page).click();
    expect(await readSlot()).toEqual([true, true, true, false, false, false]);

    expect(await readBox(powerSwitch(page))).toEqual({ x: 392, y: 487, width: 153, height: 53 });
  });

  /**
   * a at the top, b and c on the right, d at the bottom, e and f on the left, g in the middle (hp35-look.md, Display
   * digits). The same table as in LookTests.cs of the desktop app.
   */
  const segments: Record<string, string> = {
    '0': 'abcdef', '1': 'bc', '2': 'abdeg', '3': 'abcdg', '4': 'bcfg', '5': 'acdfg', '6': 'acdefg', '7': 'abc',
    '8': 'abcdefg', '9': 'abcdfg', '-': 'g', '.': '.', ' ': '',
  };

  test('each character lights its segments at each position', async ({ page }) => {
    await page.goto('/with-hp-35-display/');
    await page.getByRole('button', { name: 'Menu' }).click();
    await page.getByRole('button', { name: 'Display' }).click();
    await expect(page.locator('footer strong')).toHaveText('Display');
    await enlarge(page);
    expect(Object.keys(segments)).toHaveLength(13);
    for (const [character, expected] of Object.entries(segments)) {
      await page.keyboard.press(character === ' ' ? 'Space' : character);
      await expect(page.locator('svg[data-text]')).toHaveAttribute('data-text', character.repeat(15));
      expect(readSegments(await Frame.of(page), character.repeat(15)), character).toEqual(Array(15).fill(expected));
    }
  });

  /** M p. 12, 23 for the positions */
  test('the calculator shows its numbers at their positions', async ({ page }) => {
    await openAtDrawingSize(page);
    await click(page, '9', '8', '7', '6', '5', '4', '↑', '×', '1/x', 'CHS');
    await expectDisplay(page, '-1.025156916-12');
    const text = '-1.025156916-12';
    expect(readSegments(await Frame.of(page), text)).toEqual(Array.from(text, (character) => segments[character]));
  });

  test('a dark display has no lit segment', async ({ page }) => {
    await openAtDrawingSize(page);
    const isLit = async () => (await Frame.of(page)).contains(280, 160, 1210, 320, ([red]) => red > 0x20);
    expect(await isLit()).toBe(true);
    await powerSwitch(page).click();
    await expect(display(page)).toHaveAttribute('aria-label', '');
    expect(await isLit()).toBe(false);
  });

  /** The lit ones at the middle of each segment: a digit is 28 wide, 48 high from y 211, and leans by 5°. */
  function readSegments(frame: Frame, text: string): string[] {
    return Array.from(text, (character, position) => {
      const x = 337 + 61 * position;
      const points: [string, number, number][] = [
        ['a', x + 1.9, 213.5], ['b', x + 12.4, 224.2], ['c', x + 10.6, 245.8], ['d', x - 1.9, 256.5],
        ['e', x - 12.4, 245.8], ['f', x - 10.6, 224.2], ['g', x, 235], ['.', x, 255],
      ];

      // The point and the segment d lie on each other, so only the expected one of them is checked.
      const hidden = character === '.' ? 'd' : '.';
      return points
        .filter(([name, x, y]) => name !== hidden && frame.at(x, y)[0] > 200) // The glow is much darker.
        .map(([name]) => name)
        .join('');
    });
  }
});

const findOpening = (page: Page, key: Hp35Key) => readBox(findKey(page, key));

/** The first rectangle of a part in the drawing, without its line. */
function readBox(part: Locator) {
  return part.locator('rect').first().evaluate((element) => {
    const { x, y, width, height } = (element as unknown as SVGRectElement).getBBox();
    return { x, y, width, height };
  });
}

const parseColor = (color: string) => [1, 3, 5].map((start) => parseInt(color.slice(start, start + 2), 16));

function expectColor(name: string, expected: string, actual: Color): void {
  const parts = parseColor(expected);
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
    return new Frame(PNG.sync.read(await page.screenshot({ clip: { x: 35, y: 52, width: 1490, height: 2470 } })));
  }

  at(x: number, y: number): Color {
    const start = (Math.floor(y) * this.#image.width + Math.floor(x)) * 4;
    const { data } = this.#image;
    return [data[start]!, data[start + 1]!, data[start + 2]!];
  }

  contains(left: number, top: number, right: number, bottom: number, fits: (color: Color) => boolean): boolean {
    return this.find(left, top, right, bottom, fits).left < Infinity;
  }

  /** The colour in the middle of the first 3 × 3 pixels that all fit, so inside of a stroke and not at its edge. */
  findStroke(left: number, top: number, right: number, bottom: number, fits: (color: Color) => boolean): Color {
    const steps = [-1, 0, 1];
    for (let y = Math.ceil(top) + 1; y < bottom - 1; y++) {
      for (let x = Math.ceil(left) + 1; x < right - 1; x++) {
        if (steps.every((dy) => steps.every((dx) => fits(this.at(x + dx, y + dy))))) {
          return this.at(x, y);
        }
      }
    }

    throw new Error(`There is no stroke between ${left}, ${top} and ${right}, ${bottom}.`);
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
