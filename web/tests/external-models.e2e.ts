import { cpSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { expect, type Page, test } from '@playwright/test';

/** Models from another server, with the page in the folder `external-model`. */
const server = 'http://127.0.0.1:4180';

/** Nothing listens there. */
const stoppedServer = 'http://127.0.0.1:4181';

const external = { name: 'External', year: '1980s', url: `${server}/`, width: 300, height: 400, startHeight: 500 };
const silent = { ...external, name: 'Silent', url: `${server}/?silent` };
const stopped = { ...external, name: 'Stopped', url: `${stoppedServer}/` };
const datamath = 'TI-Datamath';

const menuButton = (page: Page) => page.getByRole('button', { name: 'Menu' });
const entry = (page: Page, name: string) => page.getByRole('listitem').getByRole('button', { name });
const models = (page: Page) => page.locator('li button[aria-current]');
const frame = (page: Page) => page.frameLocator('iframe');
const display = (page: Page) => frame(page).locator('#display');
const messages = (page: Page) => frame(page).locator('#messages');
const key = (page: Page, name: string) => frame(page).locator(`[data-key="${name}"]`);
const notice = (page: Page) => page.getByRole('dialog');
const alert = (page: Page) => page.getByRole('alert');

/**
 * Opens the site with a list in the place of the shipped one, so the HP-35 is missing. The Datamath is the last model if
 * the test stored no other one. The server of the test page counts as one of the owner unless a test says otherwise.
 */
async function open(page: Page, entries: unknown[], ownServers: string[] = [server, stoppedServer], path = '/'): Promise<void> {
  await page.addInitScript((name) => {
    try {
      if (window === top && !localStorage.getItem('calcseum.last-model')) {
        localStorage.setItem('calcseum.last-model', name);
      }
    } catch {
      // The test refuses the storage.
    }
  }, datamath);
  await page.route('**/models.json', (route) => route.fulfill({ json: { ownServers, models: entries } }));
  await page.goto(path);
  await expect(page.locator('footer strong')).toBeVisible();
}

async function choose(page: Page, name: string): Promise<void> {
  await menuButton(page).click();
  await entry(page, name).click();
}

async function openExternal(page: Page): Promise<void> {
  await open(page, [external]);
  await choose(page, external.name);
  await expect(display(page)).toBeVisible();
}

/** The texts on the label that end with "…". */
const findCutTexts = (page: Page) =>
  page.locator('.label p > *').evaluateAll((parts) =>
    parts.filter((part) => part.scrollWidth > part.clientWidth).map((part) => part.textContent));

/** The code of the external model itself: the frame in the page. */
const findCode = (page: Page) => page.frames().find((frame) => frame.parentFrame() === page.mainFrame())!;

/** REQ-32: only the file changes, as on the web server. */
test('an entry in the list of the built site adds a model, and its removal takes it away', async ({ page }, { project }) => {
  const web = join(import.meta.dirname, '..');
  const site = join(web, '.test-sites', `list-${project.name}`);
  const list = join(site, 'models.json');
  rmSync(site, { recursive: true, force: true });
  cpSync(join(web, 'dist'), site, { recursive: true });
  const before = JSON.parse(readFileSync(list, 'utf8'));
  const expectModels = async (...names: string[]) => {
    await page.goto(`/list-${project.name}/`);
    await menuButton(page).click();
    await expect(models(page)).toHaveText(names);
  };

  await expectModels('HP-35', datamath);
  writeFileSync(list, JSON.stringify({ ...before, models: [...before.models, external] }));
  await expectModels('External', 'HP-35', datamath);
  writeFileSync(list, JSON.stringify(before));
  await expectModels('HP-35', datamath);
});

/** REQ-33 */
test.describe('without a list, the built-in models remain', () => {
  const lists: [string, Parameters<Page['route']>[1]][] = [
    ['404', (route) => route.fulfill({ status: 404 })],
    ['no JSON', (route) => route.fulfill({ body: '<!doctype html>' })],
    ['wrong form', (route) => route.fulfill({ json: { models: 'External' } })],
    ['no answer', () => {}],
  ];
  for (const [name, answer] of lists) {
    test(name, async ({ page }) => {
      await page.route('**/models.json', answer);
      await page.goto('/');
      await expect(page.locator('footer strong')).toHaveText(datamath, { timeout: 10_000 });
      await expect(page.getByRole('group')).toBeVisible();
      await expect(alert(page)).toHaveCount(0);
      await menuButton(page).click();
      await expect(models(page)).toHaveText([datamath]);
    });
  }
});

/** REQ-33 */
test('only the faulty entries are missing', async ({ page, baseURL }) => {
  await open(page, [
    { ...external, name: undefined },
    { ...external, name: 'Plain HTTP', url: 'http://models.test/' },
    { ...external, name: 'Own origin', url: `${baseURL}with-second-model/` },
    { ...external, name: 'ti-datamath' },
    external,
    { ...external, name: 'EXTERNAL', year: '1990s' },
  ]);
  await menuButton(page).click();
  await expect(models(page)).toHaveText(['External', datamath]);
  await expect(alert(page)).toHaveCount(0);
});

/** REQ-34 */
test('the menu names the author of the list, and the label the one of the model', async ({ page }) => {
  await open(page, [{ ...external, author: 'Ada' }, { ...external, name: 'Without' }]);
  await menuButton(page).click();
  await expect(models(page)).toHaveText(['External by Ada', datamath, 'Without']);
  await entry(page, 'External').click();
  await expect(page.locator('footer')).toContainText('Model by Grace');
  await expect(page.locator('footer')).not.toContainText('Ada');
  await choose(page, 'Without');
  await expect(page.locator('footer')).toContainText('Model by Grace');
});

/** REQ-46: the page of the model also sends addresses of its own. */
test('the label names author, version, and the address of the list', async ({ page }) => {
  await openExternal(page);
  await expect(page.locator('.label p')).toHaveText(['External 1980s', 'Model by Grace Version 2.1', `${server}/`]);

  await choose(page, datamath);
  await expect(page.locator('footer')).not.toContainText('Grace');
  await expect(page.locator('footer')).not.toContainText(server);
});

/** REQ-47 */
for (const query of ['?no-author', '?no-version', '?blank-version']) {
  test(`a model that reports with ${query} is not shown`, async ({ page }) => {
    await open(page, [external, { ...external, name: 'Faulty', url: `${server}/${query}` }]);
    await choose(page, 'Faulty');

    // At once, and not only after the 10 seconds for a model that does not answer.
    await expect(alert(page)).toHaveText('The Faulty could not be loaded. Reload the page or choose another model.');
    await expect(page.locator('iframe')).toHaveCount(0);
    await expect(page.locator('.label p')).toHaveText(['Faulty 1980s', `${server}/${query}`]);

    await choose(page, external.name);
    await expect(display(page)).toBeVisible();
    await expect(alert(page)).toHaveCount(0);
  });
}

test('long texts of others stay in a small window', async ({ page }) => {
  await page.setViewportSize({ width: 360, height: 640 });
  const long = 'A very long name '.repeat(6).trim();
  await open(page, [{ ...external, name: long, author: long, url: `${server}/?long` }]);
  await menuButton(page).click();
  await expect(entry(page, long)).toBeInViewport({ ratio: 1 });
  await entry(page, long).click();
  await expect(display(page)).toBeVisible();
  await expect(page.locator('.label')).toBeInViewport({ ratio: 1 });
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBe(360);
  expect(await findCutTexts(page)).toEqual([long, `Model by ${'A very long author '.repeat(6).trim()}`]);
});

/** REQ-46 */
for (const [width, height] of [[360, 640], [1920, 1080]] as const) {
  test(`a version that is longer than the author is whole at ${width} × ${height}`, async ({ page }) => {
    await page.setViewportSize({ width, height });
    await open(page, [{ ...external, url: `${server}/?beta` }]);
    await choose(page, external.name);
    await expect(page.locator('.origin')).toHaveText('Model by Ada Version 1.0.0-beta.1');
    expect(await findCutTexts(page)).toEqual([]);
  });
}

/** REQ-35 */
test.describe('the server of another operator', () => {
  /** Counts the requests to it. */
  function count(page: Page): () => number {
    let requests = 0;
    page.on('request', (request) => (requests += request.url().startsWith(server) ? 1 : 0));
    return () => requests;
  }

  const refuse: [string, (page: Page) => Promise<void>][] = [
    ['button', (page) => notice(page).getByRole('button', { name: 'Cancel' }).click()],
    ['Escape', (page) => page.keyboard.press('Escape')],
  ];
  for (const [name, answer] of refuse) {
    test(`is asked for nothing after a refusal by ${name}, and the model before stays`, async ({ page }) => {
      const requests = count(page);
      await open(page, [external], []);
      await choose(page, datamath);
      await expect(page.getByRole('group', { name: datamath })).toBeVisible();
      await page.keyboard.type('7');
      const number = page.getByRole('img');
      await expect(number).toHaveAttribute('aria-label', '7.');

      for (let time = 0; time < 2; time++) {
        await choose(page, external.name);
        await expect(notice(page)).toContainText('External comes from another server: 127.0.0.1:4180.');
        await page.keyboard.press('5'); // Belongs to the notice.
        await answer(page);
        await expect(notice(page)).toHaveCount(0);
        await expect(page.locator('footer strong')).toHaveText(datamath);
      }

      await page.keyboard.press('8');
      await expect(number).toHaveAttribute('aria-label', '78.');
      expect(requests()).toBe(0);
      await page.reload();
      await expect(page.locator('footer strong')).toHaveText(datamath);
    });
  }

  test('is asked after the agreement, which counts for the whole server and after a reload', async ({ page }) => {
    const requests = count(page);
    await open(page, [external, { ...external, name: 'Neighbour' }], []);
    await choose(page, external.name);
    await expect(notice(page)).toBeVisible();
    expect(requests()).toBe(0);
    await notice(page).getByRole('button', { name: 'Load' }).click();
    await expect(display(page)).toBeVisible();
    expect(requests()).toBeGreaterThan(0);

    await page.reload();
    await expect(display(page)).toBeVisible(); // The last model
    await choose(page, 'Neighbour');
    await expect(page.locator('footer strong')).toHaveText('Neighbour');
    await expect(display(page)).toBeVisible();
    await expect(notice(page)).toHaveCount(0);
  });

  test('is not asked at the start without an agreement', async ({ page }) => {
    const requests = count(page);
    await page.addInitScript(() => localStorage.setItem('calcseum.last-model', 'External'));
    await open(page, [external], []);
    await expect(page.locator('footer strong')).toHaveText(datamath);
    await expect(page.getByRole('group')).toBeVisible();
    await expect(notice(page)).toHaveCount(0);
    expect(requests()).toBe(0);
  });

  test('is agreed to until the reload if the browser refuses to store data', async ({ page }) => {
    await page.addInitScript(() => {
      Storage.prototype.getItem = Storage.prototype.setItem = () => {
        throw new DOMException('refused', 'QuotaExceededError');
      };
    });
    await open(page, [external], []);
    await choose(page, external.name);
    await notice(page).getByRole('button', { name: 'Load' }).click();
    await expect(display(page)).toBeVisible();
    await choose(page, datamath);
    await choose(page, external.name);
    await expect(display(page)).toBeVisible();
    await expect(notice(page)).toHaveCount(0);

    await page.reload();
    await choose(page, external.name);
    await expect(notice(page)).toBeVisible();
  });
});

/** REQ-45 */
test('a model on the server of the owner loads without a notice, also at the start', async ({ page }) => {
  await openExternal(page);
  await expect(notice(page)).toHaveCount(0);
  await page.reload();
  await expect(display(page)).toBeVisible();
});

/** REQ-36 */
for (const [width, height] of [[360, 640], [1920, 1080]] as const) {
  test(`the calculator is whole at ${width} × ${height}`, async ({ page }) => {
    await page.setViewportSize({ width, height });
    await openExternal(page);
    const calculator = page.locator('iframe');
    await expect(calculator).toBeInViewport({ ratio: 1 });
    const box = (await calculator.boundingBox())!;
    expect(box.width / box.height).toBeCloseTo(0.75, 2);
    expect(box.height).toBeLessThanOrEqual(500.5);
    expect(box.height).toBeGreaterThan(width === 360 ? 400 : 499);
  });
}

/** REQ-30 */
for (const [width, height] of [[360, 640], [1920, 1080]] as const) {
  test(`a long address is readable at ${width} × ${height}`, async ({ page }) => {
    await page.setViewportSize({ width, height });
    const url = `${server}/?`.padEnd(60, 'long-');
    await open(page, [{ ...external, url }]);
    await choose(page, external.name);
    await expect(display(page)).toBeVisible();

    const address = page.locator('.address');
    await expect(address).toHaveText(url);
    await expect(address).toBeInViewport({ ratio: 1 });
    expect(await address.evaluate((element) => element.scrollWidth <= element.clientWidth)).toBe(true);
    const calculator = page.locator('iframe');
    await expect(calculator).toBeInViewport({ ratio: 1 });
    const box = (await calculator.boundingBox())!;
    const label = (await page.locator('.label').boundingBox())!;
    expect(box.width / box.height).toBeCloseTo(0.75, 2);
    expect(box.y + box.height).toBeLessThanOrEqual(label.y);
    expect(label.y + label.height).toBeLessThanOrEqual(height);
  });
}

/** REQ-36 */
test.describe('12 + 3 = is 15', () => {
  test.use({ hasTouch: true });
  const keys = ['1', '2', '+', '3', '='];

  for (const way of ['click', 'tap'] as const) {
    test(`by ${way}`, async ({ page }) => {
      await openExternal(page);
      for (const name of keys) {
        await key(page, name)[way]();
      }

      await expect(display(page)).toHaveText('15');
    });
  }

  test('by keyboard with the focus in the page', async ({ page }) => {
    await openExternal(page);
    for (const name of keys) {
      await page.keyboard.press(name);
    }

    await expect(display(page)).toHaveText('15');
    await expect(messages(page)).toHaveText(/\+1 -1 \+2 -2 \+\+ -\+ \+3 -3 \+= -=$/);
    await expect(messages(page)).not.toContainText('own+');
  });

  test('by keyboard with the focus in the frame', async ({ page }) => {
    await openExternal(page);
    await display(page).click();
    for (const name of keys) {
      await page.keyboard.press(name);
    }

    await expect(display(page)).toHaveText('15');
    await expect(messages(page)).toHaveText(/own\+1 own-1 own\+2 own-2 own\+\+ own-\+ own\+3 own-3 own\+= own-=$/);
    await expect(messages(page)).not.toHaveText(/(^| )\+/);
  });
});

/** The browser would open its search with "/", or leave the page. */
test('the page keeps the keys of a calculator from the browser, but not the shortcuts', async ({ page }) => {
  await openExternal(page);
  const isLeftToBrowser = (key: string, ctrlKey = false) =>
    page.evaluate(
      (init) => document.body.dispatchEvent(new KeyboardEvent('keydown', { ...init, bubbles: true, cancelable: true })),
      { key, ctrlKey },
    );
  expect(await isLeftToBrowser('/')).toBe(false);
  expect(await isLeftToBrowser('Backspace')).toBe(false);
  expect(await isLeftToBrowser('Tab')).toBe(true);
  expect(await isLeftToBrowser('p', true)).toBe(true);
});

/** REQ-36 */
test.describe('a held key goes up', () => {
  test('when the menu opens', async ({ page }) => {
    await openExternal(page);
    await page.keyboard.down('5');
    await menuButton(page).click();
    await expect(messages(page)).toHaveText(/\+5 release$/);
  });

  test('when the window loses the focus', async ({ page }) => {
    await openExternal(page);
    await page.keyboard.down('5');
    await expect(messages(page)).toHaveText(/\+5$/);
    await page.evaluate(() => window.dispatchEvent(new Event('blur')));
    await expect(messages(page)).toHaveText(/\+5 release$/);
  });

  test('when the frame loses the focus to the menu, which then has the keys', async ({ page }) => {
    await openExternal(page);
    await display(page).click();
    await page.keyboard.down('5');
    await menuButton(page).click();
    await expect(messages(page)).toContainText('own release');
    await page.keyboard.press('6');
    await page.keyboard.press('Escape');
    await expect(page.getByRole('listitem')).toHaveCount(0);
    await page.keyboard.press('7');
    await expect(messages(page)).toHaveText(/ \+7/);
    await expect(messages(page)).not.toContainText('6'); // Neither down nor up
  });

  test('but not by a click that brings the focus into the frame', async ({ page }) => {
    await openExternal(page);
    await page.locator('header').click({ position: { x: 300, y: 20 } });
    await key(page, '1').click();
    await expect(display(page)).toHaveText('1');
    await page.waitForTimeout(200); // A message would arrive now.
    const text = (await messages(page).innerText()).split(' ');
    expect(text.at(-1)).not.toBe('release');
  });
});

/** REQ-36, REQ-17 */
test('the menu shows the line and the entries of the model and reports the choice', async ({ page }) => {
  await openExternal(page);
  await menuButton(page).click();
  const items = page.getByRole('listitem');
  await expect(items).toHaveText(['External', datamath, 'Test engine', 'Mark', 'Licences']);
  await expect(entry(page, 'Mark')).toHaveAttribute('aria-pressed', 'false');

  await entry(page, 'Mark').click();
  await expect(items).toHaveCount(0);
  await expect(messages(page)).toHaveText(/choose:mark$/);

  await menuButton(page).click();
  await expect(items).toHaveText(['External', datamath, 'Changed engine', 'Mark', 'Licences']);
  await expect(entry(page, 'Mark')).toHaveAttribute('aria-pressed', 'true');

  await entry(page, datamath).click();
  await menuButton(page).click();
  await expect(items).toHaveText(['External', datamath, 'Simulator', 'Licences']);
});

/** REQ-37 */
test.describe('a model that does not answer', () => {
  for (const model of [silent, stopped]) {
    test(`leads to the message after 10 seconds: ${model.name}`, async ({ page }) => {
      await open(page, [external, model]);
      await choose(page, model.name);
      await expect(page.locator('iframe')).toBeHidden();
      await page.waitForTimeout(8_000);
      await expect(alert(page)).toHaveCount(0);
      await expect(page.locator('iframe')).toBeHidden();
      await expect(alert(page)).toHaveText(`The ${model.name} could not be loaded. Reload the page or choose another model.`);
      await expect(page.locator('iframe')).toHaveCount(0);

      await choose(page, model.name);
      await expect(alert(page)).toHaveCount(0); // It is tried again.
      await expect(page.locator('iframe')).toBeAttached();
      await choose(page, external.name);
      await expect(display(page)).toBeVisible();
    });
  }

  test('is asked again, because it can begin to listen late', async ({ page }) => {
    await open(page, [{ ...external, url: `${server}/?late` }]);
    await choose(page, external.name);
    await expect(display(page)).toBeVisible();
    await expect(alert(page)).toHaveCount(0);
  });

  test('does not disturb a model chosen meanwhile', async ({ page }) => {
    await open(page, [silent]);
    await choose(page, silent.name);
    await expect(page.locator('iframe')).toBeAttached();
    await choose(page, datamath);
    await expect(page.getByRole('group', { name: datamath })).toBeVisible();
    await page.keyboard.press('7');
    await page.waitForTimeout(11_000);
    await expect(alert(page)).toHaveCount(0);
    await expect(page.getByRole('img')).toHaveAttribute('aria-label', '7.');
  });
});

/** INV-7 */
test('the browser keeps the code of the model away from Calcseum', async ({ page }) => {
  await openExternal(page);
  const address = page.url();
  const attempts = await findCode(page).evaluate(() =>
    [
      () => parent.document.body.innerHTML,
      () => parent.localStorage.getItem('calcseum.last-model'),
      () => { top!.location.href = 'about:blank'; },
    ].map((attempt) => {
      try {
        attempt();
        return 'allowed';
      } catch (error) {
        return (error as Error).name;
      }
    }),
  );
  expect(attempts.slice(0, 2)).toEqual(['SecurityError', 'SecurityError']);

  await page.waitForTimeout(300); // Not each browser throws for the third one, but none may follow it.
  expect(page.url()).toBe(address);
  await expect(display(page)).toBeVisible();
  expect(await findCode(page).evaluate(() => localStorage.getItem('calcseum.last-model'))).toBeNull();
});

/** INV-7 */
test.describe('a foreign message is ignored', () => {
  async function expectUnchanged(page: Page): Promise<void> {
    await page.waitForTimeout(300); // The message arrives.
    await menuButton(page).click();
    await expect(page.locator('.engine')).toHaveText('Test engine');
  }

  test('from another window of the same origin', async ({ page }) => {
    await openExternal(page);
    await findCode(page).evaluate(
      (url) =>
        new Promise((resolve) => {
          const nested = document.createElement('iframe');
          nested.onload = resolve;
          nested.src = url;
          document.body.append(nested);
        }),
      `${server}/?nested`,
    );
    await expectUnchanged(page);
  });

  test('from another origin in the same frame', async ({ page }) => {
    await openExternal(page);
    const url = `${server.replace('127.0.0.1', 'localhost')}/?nested`;
    await findCode(page).evaluate((url) => { location.href = url; }, url);
    await expect.poll(() => findCode(page).url()).toBe(url);
    await expectUnchanged(page);
  });

  test('with a wrong version or form', async ({ page }) => {
    await openExternal(page);
    await findCode(page).evaluate(() => {
      for (const message of [
        null, 'ready', { type: 'update', engineLine: 'Wrong' }, { calcseum: 2, type: 'update', engineLine: 'Wrong' },
        { calcseum: 1, type: 'unknown', engineLine: 'Wrong' },
      ]) {
        parent.postMessage(message, '*');
      }
    });
    await expectUnchanged(page);
  });
});
