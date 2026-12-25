import { expect, type Page } from '@playwright/test';
import type { DatamathKey } from './key';

/** Helpers for the browser tests of the Datamath. */

export async function open(page: Page, path = '/'): Promise<void> {
  await startWithDatamath(page);
  await page.goto(path);
  await expect(display(page)).toHaveAttribute('aria-label', '0.');
}

/** The app starts with the model chosen last, and this one is not the start model. */
export async function startWithDatamath(page: Page): Promise<void> {
  await page.addInitScript(() => localStorage.setItem('calcseum.last-model', 'TI-Datamath'));
}

export const display = (page: Page) => page.getByRole('img');

export const powerSwitch = (page: Page) => page.getByRole('switch');

export const findKey = (page: Page, key: DatamathKey) => page.locator(`[data-key="${key}"]`);

/** The label of the showcase. */
export const label = (page: Page) => page.locator('footer');

export const drawing = (page: Page) => page.getByRole('group', { name: 'TI-Datamath' });

export async function expectDisplay(page: Page, text: string): Promise<void> {
  await expect(display(page)).toHaveAttribute('aria-label', text);
}

export async function click(page: Page, ...keys: DatamathKey[]): Promise<void> {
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

/** The place in the window for a place in the drawing. */
export async function locate(page: Page, x: number, y: number): Promise<{ x: number; y: number }> {
  const box = (await drawing(page).boundingBox())!;
  return { x: box.x + (x * box.width) / 830, y: box.y + (y * box.height) / 1460 };
}
