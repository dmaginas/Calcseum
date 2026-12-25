import { expect, type Page, test } from '@playwright/test';

/** The app without regard to a certain model. `second-model` lists what the app passes on to it. */
const second = 'A Second Model';

const menuButton = (page: Page) => page.getByRole('button', { name: 'Menu' });
const entries = (page: Page) => page.getByRole('listitem');
const calls = (page: Page) => page.locator('output');

async function openSecondModel(page: Page) {
  await page.goto('/with-second-model/');
  await menuButton(page).click();
  await page.getByRole('button', { name: second }).click();
  await expect(calls(page)).toBeAttached();
}

/** REQ-01 */
test('the menu offers a model as long as its folder exists', async ({ page }) => {
  await page.goto('/with-second-model/');
  await menuButton(page).click();
  await expect(entries(page).filter({ hasText: second })).toHaveCount(1);
  const count = await entries(page).count();

  await page.goto('/without-second-model/');
  await menuButton(page).click();
  await expect(entries(page)).toHaveCount(count - 1);
  await expect(entries(page).filter({ hasText: second })).toHaveCount(0);
});

/** REQ-02 */
test('the code of a model is loaded when it is chosen', async ({ page }) => {
  const scripts: string[] = [];
  page.on('request', (request) => {
    if (request.url().endsWith('.js')) {
      scripts.push(request.url().replace(/.*\//, ''));
    }
  });
  await page.goto('/with-second-model/');
  await expect(page.locator('footer strong')).toBeVisible();
  await expect.poll(() => scripts.length).toBe(2); // The app and the model that it starts with

  await menuButton(page).click();
  const other = page.locator('li button:not([aria-current=true])').first();
  const name = await other.innerText();
  await other.click();

  await expect(page.locator('footer')).toContainText(name);
  await expect.poll(() => scripts.length).toBe(3);
  expect(new Set(scripts).size).toBe(3);
  await menuButton(page).click();
  await expect(page.locator('li button[aria-current=true]')).toHaveText(name);
});

test('the app passes on the computer keys of the window', async ({ page }) => {
  await openSecondModel(page);

  await page.keyboard.down('5');
  await page.keyboard.up('5');
  await page.evaluate(() => window.dispatchEvent(new Event('blur')));

  await expect(calls(page)).toHaveText(/\+5 -5 release$/);
});

test('while the menu is open, the calculator gets no keys', async ({ page }) => {
  await openSecondModel(page);

  await page.keyboard.down('5');
  await menuButton(page).click();
  await expect(calls(page)).toHaveText(/\+5 release$/);
  await page.keyboard.down('6');
  await expect(calls(page)).toHaveText(/\+5 release$/);

  await page.keyboard.press('Escape');
  await expect(entries(page)).toHaveCount(0);
  await page.keyboard.down('7');
  await expect(calls(page)).toContainText('+7');
  await expect(calls(page)).not.toContainText('+6');
});

/** REQ-10 */
test.describe('after the menu, Enter belongs to the calculator', () => {
  const ways: [string, (page: Page) => Promise<void>][] = [
    ['its button', (page) => menuButton(page).click()],
    ['Escape', (page) => page.keyboard.press('Escape')],
    ['a click beside it', (page) => page.mouse.click(600, 500)],
    ['the current model', (page) => page.getByRole('button', { name: second }).click()],
  ];
  for (const [name, close] of ways) {
    test(`closed by ${name}`, async ({ page }) => {
      await openSecondModel(page);
      await menuButton(page).click();
      await expect(entries(page)).not.toHaveCount(0);
      await close(page);
      await expect(entries(page)).toHaveCount(0);

      await page.keyboard.press('Enter');

      await expect(calls(page)).toContainText('+Enter');
      await expect(entries(page)).toHaveCount(0);
    });
  }
});

/** REQ-17: the second model counts its calls, and the menu shows what it says at that moment. */
test('the menu shows the line of the model about its engine each time it opens', async ({ page }) => {
  await openSecondModel(page);
  await menuButton(page).click(); // releases the keys: the first call
  const line = page.locator('li', { hasText: 'Engine after' });
  await expect(line).toHaveText(/^Engine after \d+ calls$/);
  const before = await line.innerText();
  await expect(line.locator('button, a')).toHaveCount(0);
  await line.click();
  await expect(line).toBeVisible();

  await page.keyboard.press('Escape');
  await page.keyboard.press('5');
  await menuButton(page).click();
  await expect(line).not.toHaveText(before);
});

test('the menu opens with the keyboard alone', async ({ page }) => {
  await openSecondModel(page);
  await menuButton(page).focus();

  await page.keyboard.press('Enter');

  await expect(entries(page)).not.toHaveCount(0);
  await expect(calls(page)).not.toContainText('+Enter');
});

/** REQ-05, REQ-27 */
test('the menu leads to the licences', async ({ page }) => {
  await page.goto('/products/calcseum/');
  await menuButton(page).click();
  const opened = page.waitForEvent('popup');
  await page.getByRole('link', { name: 'Licences' }).click();
  const licences = await opened;
  await licences.waitForLoadState();
  expect(licences.url()).toContain('/products/calcseum/licences.txt');

  const text = await (await page.request.get('/products/calcseum/licences.txt')).text();
  expect(text).toContain('Copyright (c) 2026 Dimos Maginas');
  expect(text).toContain('is not connected with any calculator manufacturer');
  expect(text).toContain('The Arimo Project Authors');
  expect(text).toContain('The Tinos Project Authors');
  expect(text).toMatch(/^svelte \d/m);
  expect(text).toMatch(/^vite \d/m);
  expect(text.match(/Permission is hereby granted/g)).toHaveLength(5);
});
