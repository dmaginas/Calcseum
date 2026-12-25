import { expect, type Page } from '@playwright/test';
import type { Hp35Key } from './key';

/** Helpers for the browser tests of the HP-35. */

export async function open(page: Page, path = '/'): Promise<void> {
  await page.goto(path);
  await expectDisplay(page, '0.');
}

export const display = (page: Page) => page.getByRole('img');

export const powerSwitch = (page: Page) => page.getByRole('switch');

export const findKey = (page: Page, key: Hp35Key) => page.locator(`[data-key="${key}"]`);

/** The label of the showcase. */
export const label = (page: Page) => page.locator('footer');

export const drawing = (page: Page) => page.getByRole('group', { name: 'HP-35' });

/** After a key, the display is dark for a moment, so this waits. */
export async function expectDisplay(page: Page, text: string): Promise<void> {
  await expect(display(page)).toHaveAttribute('aria-label', text);
}

export async function click(page: Page, ...keys: Hp35Key[]): Promise<void> {
  for (const key of keys) {
    await findKey(page, key).click();
  }
}

export type Modifiers = Partial<Pick<KeyboardEvent, 'ctrlKey' | 'altKey' | 'metaKey' | 'shiftKey' | 'repeat'>>;

/** Sends a key event as a certain keyboard layout would, and tells whether the browser may still react to it. */
export function sendKey(
  page: Page,
  type: 'keydown' | 'keyup',
  key: string,
  code: string,
  init: Modifiers = {},
): Promise<boolean> {
  return page.evaluate(
    ([type, init]) =>
      document.body.dispatchEvent(new KeyboardEvent(type, { ...init, bubbles: true, cancelable: true })),
    [type, { ...init, key, code }] as const,
  );
}

/** Notes each key that goes down from now on. The result reads and empties the list. */
export async function recordKeys(page: Page): Promise<() => Promise<string[]>> {
  const list = await page.evaluateHandle(() => {
    const keys: string[] = [];
    new MutationObserver((changes) => {
      for (const { target } of changes) {
        const { down, key } = (target as SVGElement).dataset;
        if (down === 'true') {
          keys.push(key!);
        }
      }
    }).observe(document.body, { subtree: true, attributeFilter: ['data-down'] });
    return keys;
  });
  return () => list.evaluate((keys) => keys.splice(0));
}

/** The place in the window for a place in the drawing. */
export async function locate(page: Page, x: number, y: number): Promise<{ x: number; y: number }> {
  const box = (await drawing(page).boundingBox())!;
  return { x: box.x + (x * box.width) / 1490, y: box.y + (y * box.height) / 2470 };
}

/** Key, centre, and width of each opening, row by row (hp35-look.md, Keys). */
export const measuredRows: readonly { y: number; keys: readonly (readonly [Hp35Key, number, number])[] }[] = [
  { y: 682, keys: [['x^y', 329, 112], ['log', 537, 112], ['ln', 745, 112], ['e^x', 953, 112], ['CLR', 1161, 112]] },
  { y: 888, keys: [['√x', 329, 112], ['arc', 537, 112], ['sin', 745, 112], ['cos', 953, 112], ['tan', 1161, 112]] },
  { y: 1094, keys: [['1/x', 329, 112], ['x⇄y', 537, 112], ['R↓', 745, 112], ['STO', 953, 112], ['RCL', 1161, 112]] },
  { y: 1300, keys: [['↑', 431, 315], ['CHS', 745, 112], ['EEX', 953, 112], ['CLx', 1161, 112]] },
  { y: 1506, keys: [['−', 318, 112], ['7', 555, 164], ['8', 846, 164], ['9', 1137, 164]] },
  { y: 1712, keys: [['+', 318, 112], ['4', 555, 164], ['5', 846, 164], ['6', 1137, 164]] },
  { y: 1918, keys: [['×', 318, 112], ['1', 555, 164], ['2', 846, 164], ['3', 1137, 164]] },
  { y: 2124, keys: [['÷', 318, 112], ['0', 555, 164], ['.', 846, 164], ['π', 1137, 164]] },
];
