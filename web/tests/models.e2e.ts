import { expect, type Page, test } from '@playwright/test';

/** The way between the real models: the choice, the last model, and a failed load. */
const hp35 = 'HP-35';
const datamath = 'TI-Datamath';

const drawing = (page: Page, name: string) => page.getByRole('group', { name });
const display = (page: Page) => page.getByRole('img');
const message = (page: Page) => page.getByRole('alert');

/** A check mark stands before the name of the current model. */
const entry = (page: Page, name: string) => page.getByRole('listitem').getByRole('button', { name });

async function choose(page: Page, name: string): Promise<void> {
  await page.getByRole('button', { name: 'Menu' }).click();
  await entry(page, name).click();
}

async function expectModel(page: Page, name: string, text = '0.'): Promise<void> {
  await expect(drawing(page, name)).toBeVisible();
  await expect(page.getByRole('group')).toHaveCount(1);
  await expect(page.locator('footer strong')).toHaveText(name);
  await expect(display(page)).toHaveAttribute('aria-label', text);
  await expect(message(page)).toHaveCount(0);
}

async function expectMessage(page: Page, name: string): Promise<void> {
  await expect(message(page)).toHaveText(`The ${name} could not be loaded. Reload the page or choose another model.`);
  await expect(message(page)).toBeInViewport({ ratio: 1 });
  await expect(page.getByRole('group')).toHaveCount(0);
}

const press = (page: Page, ...keys: string[]) =>
  keys.reduce((before, key) => before.then(() => page.locator(`[data-key="${key}"]`).click()), Promise.resolve());

/** REQ-02, REQ-06, INV-6 */
test('the code of a model is loaded when it is chosen, and after a reload only that of the last one', async ({ page }) => {
  let models: string[] = [];
  const hosts = new Set<string>();
  page.on('request', (request) => {
    hosts.add(new URL(request.url()).host);
    const model = /\/(hp-35|datamath)-[^/]*\.js$/.exec(request.url())?.[1];
    if (model) {
      models.push(model);
    }
  });
  await page.goto('/');
  await expectModel(page, hp35);
  expect(models).toEqual(['hp-35']);

  await choose(page, datamath);
  await expectModel(page, datamath);
  expect(models).toEqual(['hp-35', 'datamath']);

  models = [];
  await page.reload();
  await expectModel(page, datamath);
  expect(models).toEqual(['datamath']);
  expect(hosts.size).toBe(1);
});

test('while the code of a model is loading, the showcase is empty', async ({ page }) => {
  let release = () => {};
  const released = new Promise<void>((resolve) => (release = resolve));
  await page.route('**/hp-35-*.js', async (route) => {
    await released;
    await route.continue();
  });
  await page.goto('/');
  await expect(page.locator('footer strong')).toHaveText(hp35);
  await expect(page.locator('.wall > *')).toHaveCount(0);

  release();
  await expectModel(page, hp35);
  await expect(page.locator('.wall > *')).toHaveCount(1);
});

/** REQ-04 */
test.describe('a chosen model has no earlier numbers', () => {
  const states: [string, (page: Page) => Promise<void>][] = [
    ['with numbers', (page) => press(page, '1', '↑', '5', 'STO')],
    ['switched off', (page) => page.getByRole('switch').click()],
    ['with a blinking zero', (page) => press(page, '1', '↑', '0', '÷')],
  ];
  for (const [name, prepare] of states) {
    test(name, async ({ page }) => {
      await page.goto('/');
      await expectModel(page, hp35);
      await prepare(page);
      await choose(page, datamath);
      await expectModel(page, datamath);

      await choose(page, hp35);
      await expectModel(page, hp35);
      await expect(page.getByRole('switch')).toHaveAttribute('aria-checked', 'true');
      for (const key of ['RCL', 'R↓']) {
        await press(page, key);
        await expectModel(page, hp35);
      }
    });
  }

  test('but the current one keeps them', async ({ page }) => {
    await page.goto('/');
    await press(page, '1', '↑', '5');
    await choose(page, hp35);
    await expectModel(page, hp35, '5.');
    await press(page, '+');
    await expectModel(page, hp35, '6.');
  });
});

/** REQ-03 */
test.describe('a model that cannot be loaded', () => {
  const hp35Code = '**/hp-35-*.js';

  test('shows a message, and another model works', async ({ page }) => {
    await page.route(hp35Code, (route) => route.abort());
    await page.goto('/');
    await expectMessage(page, hp35); // The start model

    await page.getByRole('button', { name: 'Menu' }).click();
    for (const name of [hp35, datamath]) {
      await expect(entry(page, name)).toBeVisible();
    }

    await entry(page, datamath).click();
    await expectModel(page, datamath);
    await press(page, '2', '+', '3', '=');
    await expectModel(page, datamath, '5.');

    await choose(page, hp35);
    await expectMessage(page, hp35);
  });

  test('is tried again after a reload', async ({ page }) => {
    await page.route(hp35Code, (route) => route.fulfill({ status: 404 }));
    await page.goto('/');
    await choose(page, datamath);
    await expectModel(page, datamath);
    await choose(page, hp35);
    await expectMessage(page, hp35);

    await page.unroute(hp35Code);
    await page.reload();
    await expectModel(page, hp35);
  });

  test('can be chosen again when the connection is back', async ({ page }) => {
    await page.route(hp35Code, (route) => route.abort());
    await page.goto('/');
    await expectMessage(page, hp35);

    await page.unroute(hp35Code);
    await choose(page, hp35);
    await expectModel(page, hp35);
  });

  test('names itself in the message in a small window', async ({ page }) => {
    await page.setViewportSize({ width: 360, height: 640 });
    await page.route('**/datamath-*.js', (route) => route.abort());
    await page.goto('/');
    await choose(page, datamath);
    await expectMessage(page, datamath);
  });

  test('does not disturb a model chosen meanwhile', async ({ page }) => {
    let fail = () => {};
    const failed = new Promise<void>((resolve) => (fail = resolve));
    await page.route(hp35Code, async (route) => {
      await failed;
      await route.abort();
    });
    await page.goto('/');
    await choose(page, datamath);
    await expectModel(page, datamath);
    await press(page, '7');

    const end = page.waitForEvent('requestfailed');
    fail();
    await end;
    await page.waitForTimeout(200); // The app hears of it.
    await expectModel(page, datamath, '7.');
  });
});

/** REQ-06 */
test('an unknown last model leads to the start model', async ({ page }) => {
  await page.addInitScript(() => localStorage.setItem('calcseum.last-model', 'HP-65'));
  await page.goto('/');
  await expectModel(page, hp35);
});

/** REQ-06: a browser can refuse the storage itself or each access to it. */
const refusals: [string, () => void][] = [
  ['storage', () => {
    Object.defineProperty(window, 'localStorage', {
      get() {
        throw new DOMException('refused', 'SecurityError');
      },
    });
  }],
  ['reading and writing', () => {
    Storage.prototype.getItem = Storage.prototype.setItem = () => {
      throw new DOMException('refused', 'QuotaExceededError');
    };
  }],
];
for (const [name, refuse] of refusals) {
  test(`without ${name}, the app works without a message`, async ({ page }) => {
    const errors: Error[] = [];
    page.on('pageerror', (error) => errors.push(error));
    await page.addInitScript(refuse);
    await page.goto('/');
    await expectModel(page, hp35);
    await choose(page, datamath);
    await expectModel(page, datamath);
    await page.reload();
    await expectModel(page, hp35);
    expect(errors).toEqual([]);
  });
}

/** REQ-26 */
test('a site without the HP-35 starts with the Datamath', async ({ page }) => {
  await page.goto('/without-hp-35/');
  await expectModel(page, datamath);
});

/** REQ-46 */
for (const name of [hp35, datamath]) {
  test(`the label of the ${name} names author, version, and the address of the site`, async ({ page, baseURL }) => {
    await page.goto('/products/calcseum/index.html?query#hash');
    await choose(page, name);
    await expectModel(page, name);
    await expect(page.locator('.label p').nth(1)).toHaveText('Model by Dimos Maginas Version 1.0.0');
    await expect(page.locator('.label p').nth(2)).toHaveText(`${baseURL}products/calcseum/`);
  });
}

/** REQ-17 */
for (const name of [hp35, datamath]) {
  test(`the menu shows the engine of the ${name}`, async ({ page }) => {
    await page.goto('/');
    await choose(page, name);
    await expectModel(page, name);
    await page.getByRole('button', { name: 'Menu' }).click();

    await expect(page.getByRole('listitem')).toHaveText([hp35, datamath, 'Simulator', 'Licences']);
    await expect(page.getByRole('button', { name: 'Simulator' })).toHaveCount(0);
    await expect(page.getByText('Simulator')).toHaveCSS('color', 'rgb(98, 101, 107)');
  });
}
