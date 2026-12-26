import { expect, type Page, test } from '@playwright/test';
import list from '../public/models.json' with { type: 'json' };

/**
 * The way between the models: the choice, the last model, and a failed load. The site has its shipped list. The test
 * server answers in the place of the server of the owner, so the page in `external-model` stands in for the HP-35.
 */
const hp35 = 'HP-35';
const datamath = 'TI-Datamath';
const modelServer = 'http://127.0.0.1:4180';
const datamathCode = '**/datamath-*.js';

const drawing = (page: Page, name: string) => page.getByRole('group', { name });
const display = (page: Page) => page.getByRole('img');
const frame = (page: Page) => page.locator('iframe');
const message = (page: Page) => page.getByRole('alert');

/** A check mark stands before the name of the current model. */
const entry = (page: Page, name: string) => page.getByRole('listitem').getByRole('button', { name });

async function choose(page: Page, name: string): Promise<void> {
  await page.getByRole('button', { name: 'Menu' }).click();
  await entry(page, name).click();
}

/** Shows the HP-35, or the Datamath with this text in its display. */
async function expectModel(page: Page, name: string, text = '0.'): Promise<void> {
  if (name === hp35) {
    await expect(frame(page)).toBeVisible();
    await expect(page.getByRole('group')).toHaveCount(0);
  } else {
    await expect(drawing(page, name)).toBeVisible();
    await expect(page.getByRole('group')).toHaveCount(1);
    await expect(display(page)).toHaveAttribute('aria-label', text);
    await expect(frame(page)).toHaveCount(0);
  }

  await expect(page.locator('footer strong')).toHaveText(name);
  await expect(message(page)).toHaveCount(0);
}

async function expectMessage(page: Page, name: string, timeout?: number): Promise<void> {
  await expect(message(page)).toHaveText(`The ${name} could not be loaded. Reload the page or choose another model.`, { timeout });
  await expect(message(page)).toBeInViewport({ ratio: 1 });
  await expect(page.getByRole('group')).toHaveCount(0);
  await expect(frame(page)).toHaveCount(0);
}

const storeLastModel = (page: Page, name: string) =>
  page.addInitScript((name) => localStorage.setItem('calcseum.last-model', name), name);

const press = (page: Page, ...keys: string[]) =>
  keys.reduce((before, key) => before.then(() => page.locator(`[data-key="${key}"]`).click()), Promise.resolve());

/** REQ-02, REQ-06, INV-6 */
test('a model is loaded when it is chosen, and after a reload only the last one', async ({ page }) => {
  let models: string[] = [];
  const hosts = new Set<string>();
  page.on('request', (request) => {
    const { host, pathname } = new URL(request.url());
    hosts.add(host);
    const model = /\/(hp-35)\/$|\/(datamath)-[^/]*\.js$/.exec(pathname);
    if (model) {
      models.push(model[1] ?? model[2]!);
    }
  });
  await page.goto('/');
  await expectModel(page, hp35);
  await expect(page.getByRole('dialog')).toHaveCount(0);
  expect(models).toEqual(['hp-35']);

  await choose(page, datamath);
  await expectModel(page, datamath);
  expect(models).toEqual(['hp-35', 'datamath']);
  expect(hosts.size).toBe(2); // The site and the server of the HP-35

  models = [];
  hosts.clear();
  await page.reload();
  await expectModel(page, datamath);
  expect(models).toEqual(['datamath']);
  expect(hosts.size).toBe(1);
});

/** REQ-06: the name is the same as that of the HP-35 that was built in. */
test('the last model can be the HP-35', async ({ page }) => {
  await storeLastModel(page, hp35);
  await page.goto('/');
  await expectModel(page, hp35);
  await expect(page.getByRole('dialog')).toHaveCount(0);
});

test('while the code of a model is loading, the showcase is empty', async ({ page }) => {
  let release = () => {};
  const released = new Promise<void>((resolve) => (release = resolve));
  await page.route(datamathCode, async (route) => {
    await released;
    await route.continue();
  });
  await storeLastModel(page, datamath);
  await page.goto('/');
  await expect(page.locator('footer strong')).toHaveText(datamath);
  await expect(page.locator('.wall > *')).toHaveCount(0);

  release();
  await expectModel(page, datamath);
  await expect(page.locator('.wall > *')).toHaveCount(1);
});

/** REQ-04 */
test.describe('a chosen model has no earlier numbers', () => {
  const states: [string, (page: Page) => Promise<void>][] = [
    ['with numbers', (page) => press(page, '1', '+', '5', '=')],
    ['switched off', (page) => page.getByRole('switch').click()],
    ['with an overflow', (page) => press(page, '1', '÷', '0', '=')],
  ];
  for (const [name, prepare] of states) {
    test(name, async ({ page }) => {
      await page.goto('/');
      await choose(page, datamath);
      await expectModel(page, datamath);
      await prepare(page);
      await choose(page, hp35);
      await expectModel(page, hp35);

      await choose(page, datamath);
      await expectModel(page, datamath);
      await expect(page.getByRole('switch')).toHaveAttribute('aria-checked', 'true');
      await press(page, '3', '=');
      await expectModel(page, datamath, '3.');
    });
  }

  test('but the current one keeps them', async ({ page }) => {
    await page.goto('/');
    await choose(page, datamath);
    await press(page, '1', '+', '5');
    await choose(page, datamath);
    await expectModel(page, datamath, '5.');
    await press(page, '=');
    await expectModel(page, datamath, '6.');
  });
});

/** REQ-03 */
test.describe('a model that cannot be loaded', () => {
  /** REQ-06, REQ-37 */
  test('shows a message at the first visit if its server is stopped, and the Datamath works', async ({ page }) => {
    await page.route(`${modelServer}/**`, (route) => route.abort());
    await page.goto('/');
    await expect(page.locator('footer strong')).toHaveText(hp35);
    await expectMessage(page, hp35, 15_000); // The app waits 10 seconds.

    await page.getByRole('button', { name: 'Menu' }).click();
    for (const name of [hp35, datamath]) {
      await expect(entry(page, name)).toBeVisible();
    }

    await entry(page, datamath).click();
    await expectModel(page, datamath);
    await press(page, '2', '+', '3', '=');
    await expectModel(page, datamath, '5.');
  });

  test('shows a message, and another model works', async ({ page }) => {
    await page.route(datamathCode, (route) => route.abort());
    await storeLastModel(page, datamath);
    await page.goto('/');
    await expectMessage(page, datamath); // At the start
    await choose(page, hp35);
    await expectModel(page, hp35);
    await choose(page, datamath);
    await expectMessage(page, datamath);
  });

  test('is tried again after a reload', async ({ page }) => {
    await page.route(datamathCode, (route) => route.fulfill({ status: 404 }));
    await page.goto('/');
    await expectModel(page, hp35);
    await choose(page, datamath);
    await expectMessage(page, datamath);

    await page.unroute(datamathCode);
    await page.reload();
    await expectModel(page, datamath);
  });

  test('can be chosen again when the connection is back', async ({ page }) => {
    await page.route(datamathCode, (route) => route.abort());
    await page.goto('/');
    await choose(page, datamath);
    await expectMessage(page, datamath);

    await page.unroute(datamathCode);
    await choose(page, datamath);
    await expectModel(page, datamath);
  });

  test('names itself in the message in a small window', async ({ page }) => {
    await page.setViewportSize({ width: 360, height: 640 });
    await page.route(datamathCode, (route) => route.abort());
    await page.goto('/');
    await choose(page, datamath);
    await expectMessage(page, datamath);
  });

  test('does not disturb a model chosen meanwhile', async ({ page }) => {
    let fail = () => {};
    const failed = new Promise<void>((resolve) => (fail = resolve));
    await page.route(datamathCode, async (route) => {
      await failed;
      await route.abort();
    });
    await storeLastModel(page, datamath);
    await page.goto('/');
    await choose(page, hp35);
    await expectModel(page, hp35);

    const end = page.waitForEvent('requestfailed');
    fail();
    await end;
    await page.waitForTimeout(200); // The app hears of it.
    await expectModel(page, hp35);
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
test('a site without external models starts with the Datamath', async ({ page }) => {
  await page.route('**/models.json', (route) => route.fulfill({ json: { ownServers: [], models: [] } }));
  await page.goto('/');
  await expectModel(page, datamath);
});

/** REQ-46 */
test('the label of the HP-35 names the address of the list', async ({ page }) => {
  await page.goto('/');
  await expectModel(page, hp35);
  await expect(page.locator('.label p').first()).toHaveText('HP-35 1972');
  await expect(page.locator('.label p').nth(2)).toHaveText(`${modelServer}/hp-35/`);
});

/** REQ-46 */
test('the label of the Datamath names author, version, and the address of the site', async ({ page, baseURL }) => {
  await page.goto('/products/calcseum/index.html?query#hash');
  await choose(page, datamath);
  await expectModel(page, datamath);
  await expect(page.locator('.label p').nth(1)).toHaveText('Model by Dimos Maginas Version 1.0.0');
  await expect(page.locator('.label p').nth(2)).toHaveText(`${baseURL}products/calcseum/`);
});

/** REQ-17 */
test('the menu shows the engine of the Datamath', async ({ page }) => {
  await page.goto('/');
  await choose(page, datamath);
  await expectModel(page, datamath);
  await page.getByRole('button', { name: 'Menu' }).click();

  const names = [...list.models.map(({ name }) => name), datamath].sort();
  await expect(page.getByRole('listitem')).toHaveText([...names, 'Simulator', 'Licences']);
  await expect(page.getByRole('button', { name: 'Simulator' })).toHaveCount(0);
  await expect(page.getByText('Simulator')).toHaveCSS('color', 'rgb(98, 101, 107)');
});
